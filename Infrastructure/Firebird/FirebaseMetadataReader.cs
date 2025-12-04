using DbMetaTool.Domain;
using DbMetaTool.Infrastructure.Sql;
using FirebirdSql.Data.FirebirdClient;

namespace DbMetaTool.Infrastructure.Firebird
{
    /// <summary>
    /// Odczytuje metadane z systemowych tabel Firebirda:
    /// domeny, tabele, kolumny, procedury i ich parametry.
    /// </summary>
    internal sealed class FirebirdMetadataReader
    {
        private readonly string _connectionString;

        ///<submit>
        /// Tworzy nową instancję czytnika metadanych Firebird.
        ///
        /// <parameter name="connectionString">
        /// Connection string do bazy danych Firebird, z której mają być odczytywane metadane.
        /// </parameter>
        ///
        /// <returns>
        /// Nowa instancja klasy <see cref="FirebirdMetadataReader"/>.
        /// </returns>
        ///
        /// <exception cref="ArgumentNullException">
        /// Rzucany, gdy connectionString jest null.
        /// </exception>
        ///</submit>
        public FirebirdMetadataReader(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        ///<submit>
        /// Pobiera listę domen użytkownika z systemowych tabel Firebirda.
        /// Filtruje domeny systemowe oraz domeny o nazwach zaczynających się od 'RDB$'.
        ///
        /// <returns>
        /// Kolekcja obiektów <see cref="DomainDefinition"/> z informacją o typie, NOT NULL i DEFAULT.
        /// </returns>
        ///</submit>
        public IReadOnlyList<DomainDefinition> GetDomains()
        {
            var result = new List<DomainDefinition>();

            using var connection = new FbConnection(_connectionString);
            connection.Open();

            const string sql = @"
                                SELECT
                                    TRIM(f.RDB$FIELD_NAME) AS DOMAIN_NAME,
                                    TRIM(COALESCE(t.RDB$TYPE_NAME, '')) AS FIELD_TYPE,
                                    f.RDB$FIELD_LENGTH,
                                    f.RDB$FIELD_PRECISION,
                                    f.RDB$FIELD_SCALE,
                                    f.RDB$NULL_FLAG,
                                    f.RDB$DEFAULT_SOURCE
                                FROM RDB$FIELDS f
                                LEFT JOIN RDB$TYPES t
                                  ON t.RDB$FIELD_NAME = 'RDB$FIELD_TYPE'
                                 AND t.RDB$TYPE = f.RDB$FIELD_TYPE
                                WHERE (f.RDB$SYSTEM_FLAG IS NULL OR f.RDB$SYSTEM_FLAG = 0)
                                  AND f.RDB$FIELD_NAME NOT LIKE 'RDB$%'";

            using var cmd = new FbCommand(sql, connection);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                var name = reader.GetString(0).Trim();
                var fieldType = reader.IsDBNull(1) ? string.Empty : reader.GetString(1).Trim();
                var length = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2);
                var precision = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3);
                var scale = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4);
                var notNull = !reader.IsDBNull(5) && reader.GetInt16(5) == 1;
                var defaultSource = reader.IsDBNull(6) ? null : reader.GetString(6).Trim();

                var dataType = SqlTypeFormatter.FormatType(fieldType, length, precision, scale);
                result.Add(new DomainDefinition(name, dataType, notNull, defaultSource));
            }

            return result;
        }

        ///<submit>
        /// Pobiera listę tabel użytkownika (bez widoków) oraz ich kolumn.
        ///
        /// <returns>
        /// Kolekcja obiektów <see cref="TableDefinition"/> reprezentujących tabele i ich kolumny.
        /// </returns>
        ///</submit>
        public IReadOnlyList<TableDefinition> GetTables()
        {
            var result = new List<TableDefinition>();

            using var connection = new FbConnection(_connectionString);
            connection.Open();

            const string sqlTables = @"
                                        SELECT
                                            TRIM(r.RDB$RELATION_NAME) AS TABLE_NAME
                                        FROM RDB$RELATIONS r
                                        WHERE (r.RDB$SYSTEM_FLAG IS NULL OR r.RDB$SYSTEM_FLAG = 0)
                                          AND r.RDB$VIEW_BLR IS NULL
                                        ORDER BY TABLE_NAME";

            using var cmdTables = new FbCommand(sqlTables, connection);
            using var readerTables = cmdTables.ExecuteReader();

            var tableNames = new List<string>();

            while (readerTables.Read())
            {
                tableNames.Add(readerTables.GetString(0).Trim());
            }

            foreach (var tableName in tableNames)
            {
                var columns = GetColumns(connection, tableName);
                result.Add(new TableDefinition(tableName, columns));
            }

            return result;
        }

        ///<submit>
        /// Pobiera metadane kolumn dla jednej tabeli:
        /// nazwę kolumny, domenę, typ, NOT NULL, DEFAULT.
        ///
        /// <parameter name="connection">
        /// Otwarte połączenie do bazy danych Firebird.
        /// </parameter>
        /// <parameter name="tableName">
        /// Nazwa tabeli, dla której mają zostać pobrane kolumny.
        /// </parameter>
        ///
        /// <returns>
        /// Kolekcja obiektów <see cref="ColumnDefinition"/> opisujących kolumny tabeli.
        /// </returns>
        ///</submit>
        private static IReadOnlyList<ColumnDefinition> GetColumns(FbConnection connection, string tableName)
        {
            const string sql = @"
                                SELECT
                                    TRIM(rf.RDB$FIELD_NAME) AS COLUMN_NAME,
                                    TRIM(f.RDB$FIELD_NAME) AS DOMAIN_NAME,
                                    TRIM(COALESCE(t.RDB$TYPE_NAME, '')) AS FIELD_TYPE,
                                    f.RDB$FIELD_LENGTH,
                                    f.RDB$FIELD_PRECISION,
                                    f.RDB$FIELD_SCALE,
                                    f.RDB$NULL_FLAG,
                                    f.RDB$DEFAULT_SOURCE
                                FROM RDB$RELATION_FIELDS rf
                                JOIN RDB$FIELDS f
                                  ON rf.RDB$FIELD_SOURCE = f.RDB$FIELD_NAME
                                LEFT JOIN RDB$TYPES t
                                  ON t.RDB$FIELD_NAME = 'RDB$FIELD_TYPE'
                                 AND t.RDB$TYPE = f.RDB$FIELD_TYPE
                                WHERE rf.RDB$RELATION_NAME = @TABLE_NAME
                                ORDER BY rf.RDB$FIELD_POSITION";

            using var cmd = new FbCommand(sql, connection);
            cmd.Parameters.AddWithValue("@TABLE_NAME", tableName);

            using var reader = cmd.ExecuteReader();
            var result = new List<ColumnDefinition>();

            while (reader.Read())
            {
                var columnName = reader.GetString(0).Trim();
                var domainNameRaw = reader.IsDBNull(1) ? null : reader.GetString(1);
                var domainName = domainNameRaw?.Trim();
                var fieldType = reader.IsDBNull(2) ? string.Empty : reader.GetString(2).Trim();
                var length = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3);
                var precision = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4);
                var scale = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5);
                var notNull = !reader.IsDBNull(6) && reader.GetInt16(6) == 1;
                var defaultSource = reader.IsDBNull(7) ? null : reader.GetString(7).Trim();

                var dataType = SqlTypeFormatter.FormatType(fieldType, length, precision, scale);
                result.Add(new ColumnDefinition(columnName, domainName, dataType, notNull, defaultSource));
            }

            return result;
        }

        ///<submit>
        /// Pobiera listę procedur użytkownika oraz ich definicje,
        /// w tym parametry IN/OUT oraz tekst źródłowy ciała procedury.
        ///
        /// <returns>
        /// Kolekcja obiektów <see cref="ProcedureDefinition"/> reprezentujących procedury.
        /// </returns>
        ///</submit>
        public IReadOnlyList<ProcedureDefinition> GetProcedures()
        {
            var result = new List<ProcedureDefinition>();

            using var connection = new FbConnection(_connectionString);
            connection.Open();

            const string sqlProcedures = @"
                                        SELECT
                                            TRIM(p.RDB$PROCEDURE_NAME) AS PROC_NAME,
                                            p.RDB$PROCEDURE_SOURCE
                                        FROM RDB$PROCEDURES p
                                        WHERE (p.RDB$SYSTEM_FLAG IS NULL OR p.RDB$SYSTEM_FLAG = 0)
                                        ORDER BY PROC_NAME";

            using var cmdProcedures = new FbCommand(sqlProcedures, connection);
            using var readerProcedures = cmdProcedures.ExecuteReader();

            var procedures = new List<(string Name, string BodySource)>();

            while (readerProcedures.Read())
            {
                var name = readerProcedures.GetString(0).Trim();
                var body = readerProcedures.IsDBNull(1) ? string.Empty : readerProcedures.GetString(1);
                procedures.Add((name, body));
            }

            foreach (var proc in procedures)
            {
                var (inputs, outputs) = GetProcedureParameters(connection, proc.Name);
                result.Add(new ProcedureDefinition(proc.Name, inputs, outputs, proc.BodySource));
            }

            return result;
        }

        ///<submit>
        /// Pobiera parametry wejściowe (IN) oraz wyjściowe (OUT) procedury Firebird
        /// z systemowych tabel metadanych.
        ///
        /// <parameter name="connection">
        /// Otwarte połączenie do bazy danych Firebird.
        /// </parameter>
        /// <parameter name="procedureName">
        /// Nazwa procedury, dla której mają zostać pobrane parametry.
        /// </parameter>
        ///
        /// <returns>
        /// Krotka zawierająca:
        /// - listę parametrów wejściowych (Inputs),
        /// - listę parametrów wyjściowych (Outputs).
        /// </returns>
        ///</submit>
        private static (IReadOnlyList<ProcedureParameterDefinition> Inputs, IReadOnlyList<ProcedureParameterDefinition> Outputs)
            GetProcedureParameters(FbConnection connection, string procedureName)
        {
            const string sql = @"
                                SELECT
                                    TRIM(pp.RDB$PARAMETER_NAME) AS PARAM_NAME,
                                    pp.RDB$PARAMETER_TYPE,
                                    TRIM(f.RDB$FIELD_NAME) AS DOMAIN_NAME,
                                    TRIM(COALESCE(t.RDB$TYPE_NAME, '')) AS FIELD_TYPE,
                                    f.RDB$FIELD_LENGTH,
                                    f.RDB$FIELD_PRECISION,
                                    f.RDB$FIELD_SCALE
                                FROM RDB$PROCEDURE_PARAMETERS pp
                                JOIN RDB$FIELDS f
                                  ON pp.RDB$FIELD_SOURCE = f.RDB$FIELD_NAME
                                LEFT JOIN RDB$TYPES t
                                  ON t.RDB$FIELD_NAME = 'RDB$FIELD_TYPE'
                                 AND t.RDB$TYPE = f.RDB$FIELD_TYPE
                                WHERE pp.RDB$PROCEDURE_NAME = @PROC_NAME
                                ORDER BY pp.RDB$PARAMETER_TYPE, pp.RDB$PARAMETER_NUMBER";

            using var cmd = new FbCommand(sql, connection);
            cmd.Parameters.AddWithValue("@PROC_NAME", procedureName);

            using var reader = cmd.ExecuteReader();

            var inputs = new List<ProcedureParameterDefinition>();
            var outputs = new List<ProcedureParameterDefinition>();

            while (reader.Read())
            {
                var paramName = reader.GetString(0).Trim();
                var paramType = reader.GetInt16(1); // 0 = INPUT, 1 = OUTPUT
                var domainNameRaw = reader.IsDBNull(2) ? null : reader.GetString(2);
                var domainName = domainNameRaw?.Trim();
                var fieldType = reader.IsDBNull(3) ? string.Empty : reader.GetString(3).Trim();
                var length = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4);
                var precision = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5);
                var scale = reader.IsDBNull(6) ? (int?)null : reader.GetInt32(6);

                var dataType = SqlTypeFormatter.FormatType(fieldType, length, precision, scale);
                var def = new ProcedureParameterDefinition(paramName, domainName, dataType);

                if (paramType == 0)
                {
                    inputs.Add(def);
                }
                else
                {
                    outputs.Add(def);
                }
            }

            return (inputs, outputs);
        }
    }

}