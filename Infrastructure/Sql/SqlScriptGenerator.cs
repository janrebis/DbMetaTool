using System.Text;
using DbMetaTool.Domain;

namespace DbMetaTool.Infrastructure.Sql
{
    /// <summary>
    /// Generuje skrypty SQL (.sql) na podstawie obiektów domeny:
    /// domen, tabel oraz procedur.
    /// </summary>
    internal sealed class SqlScriptGenerator
    {
        ///<submit>
        /// Generuje skrypt CREATE DOMAIN dla podanej definicji domeny.
        ///
        /// <parameter name="domain">
        /// Definicja domeny, zawierająca nazwę, typ, NOT NULL oraz DEFAULT.
        /// </parameter>
        ///
        /// <returns>
        /// Skrypt SQL tworzący domenę (wraz z komentarzem informacyjnym).
        /// </returns>
        ///
        /// <exception cref="ArgumentNullException">
        /// Rzucany, gdy domain jest null.
        /// </exception>
        ///</submit>
        public string GenerateDomainScript(DomainDefinition domain)
        {
            if (domain == null) throw new ArgumentNullException(nameof(domain));

            var sb = new StringBuilder();
            sb.AppendLine($"/* GENERATED DOMAIN {domain.Name} */");
            sb.Append($"CREATE OR ALTER DOMAIN \"{domain.Name}\" AS {domain.DataType}");

            if (!string.IsNullOrWhiteSpace(domain.DefaultSource))
            {
                sb.Append(' ');
                sb.Append(domain.DefaultSource.Trim());
            }

            if (domain.NotNull)
            {
                sb.Append(" NOT NULL");
            }

            sb.AppendLine(";");
            return sb.ToString();
        }

        ///<submit>
        /// Generuje skrypt CREATE TABLE dla podanej definicji tabeli.
        /// Uwzględnia nazwę tabeli oraz wszystkie kolumny i ich atrybuty.
        ///
        /// <parameter name="table">
        /// Definicja tabeli, zawierająca nazwę oraz listę kolumn.
        /// </parameter>
        ///
        /// <returns>
        /// Skrypt SQL tworzący tabelę (wraz z komentarzem informacyjnym).
        /// </returns>
        ///
        /// <exception cref="ArgumentNullException">
        /// Rzucany, gdy table jest null.
        /// </exception>
        ///</submit>
        public string GenerateTableScript(TableDefinition table)
        {
            if (table == null) throw new ArgumentNullException(nameof(table));

            var sb = new StringBuilder();
            sb.AppendLine($"/* GENERATED TABLE {table.Name} */");
            sb.AppendLine($"CREATE OR ALTER TABLE \"{table.Name}\" (");

            for (int i = 0; i < table.Columns.Count; i++)
            {
                var column = table.Columns[i];
                sb.Append("    \"");
                sb.Append(column.Name);
                sb.Append("\" ");

                if (!string.IsNullOrWhiteSpace(column.DomainName) &&
                    !column.DomainName.StartsWith("RDB$", StringComparison.OrdinalIgnoreCase))
                {
                    sb.Append('"');
                    sb.Append(column.DomainName);
                    sb.Append('"');
                }
                else
                {
                    sb.Append(column.DataType);
                }

                if (!string.IsNullOrWhiteSpace(column.DefaultSource))
                {
                    sb.Append(' ');
                    sb.Append(column.DefaultSource.Trim());
                }

                if (column.NotNull)
                {
                    sb.Append(" NOT NULL");
                }

                if (i < table.Columns.Count - 1)
                {
                    sb.AppendLine(",");
                }
                else
                {
                    sb.AppendLine();
                }
            }

            sb.AppendLine(");");
            return sb.ToString();
        }

        ///<submit>
        /// Generuje skrypt CREATE OR ALTER PROCEDURE dla podanej definicji procedury.
        /// Skrypt zawiera:
        /// - nagłówek procedury z parametrami wejściowymi (IN),
        /// - sekcję RETURNS z parametrami wyjściowymi (OUT),
        /// - ciało procedury (BODY SOURCE).
        ///
        /// <parameter name="procedure">
        /// Definicja procedury składowanej.
        /// </parameter>
        ///
        /// <returns>
        /// Skrypt SQL tworzący lub modyfikujący procedurę.
        /// </returns>
        ///
        /// <exception cref="ArgumentNullException">
        /// Rzucany, gdy procedure jest null.
        ///</exception>
        ///</submit>
        public string GenerateProcedureScript(ProcedureDefinition procedure)
        {
            if (procedure == null) throw new ArgumentNullException(nameof(procedure));

            var sb = new StringBuilder();
            sb.AppendLine($"/* GENERATED PROCEDURE {procedure.Name} */");

            sb.Append($"CREATE OR ALTER PROCEDURE \"{procedure.Name}\"");

            if (procedure.InputParameters.Any())
            {
                sb.AppendLine();
                sb.AppendLine("(");

                for (int i = 0; i < procedure.InputParameters.Count; i++)
                {
                    var p = procedure.InputParameters[i];
                    sb.Append("    \"");
                    sb.Append(p.Name);
                    sb.Append("\" ");

                    if (!string.IsNullOrWhiteSpace(p.DomainName) &&
                        !p.DomainName.StartsWith("RDB$", StringComparison.OrdinalIgnoreCase))
                    {
                        sb.Append('"');
                        sb.Append(p.DomainName);
                        sb.Append('"');
                    }
                    else
                    {
                        sb.Append(p.DataType);
                    }

                    if (i < procedure.InputParameters.Count - 1)
                    {
                        sb.AppendLine(",");
                    }
                    else
                    {
                        sb.AppendLine();
                    }
                }

                sb.Append(')');
            }

            if (procedure.OutputParameters.Any())
            {
                sb.AppendLine();
                sb.AppendLine("RETURNS (");

                for (int i = 0; i < procedure.OutputParameters.Count; i++)
                {
                    var p = procedure.OutputParameters[i];
                    sb.Append("    \"");
                    sb.Append(p.Name);
                    sb.Append("\" ");

                    if (!string.IsNullOrWhiteSpace(p.DomainName) &&
                        !p.DomainName.StartsWith("RDB$", StringComparison.OrdinalIgnoreCase))
                    {
                        sb.Append('"');
                        sb.Append(p.DomainName);
                        sb.Append('"');
                    }
                    else
                    {
                        sb.Append(p.DataType);
                    }

                    if (i < procedure.OutputParameters.Count - 1)
                    {
                        sb.AppendLine(",");
                    }
                    else
                    {
                        sb.AppendLine();
                    }
                }

                sb.Append(')');
            }

            sb.AppendLine();
            sb.AppendLine("AS");

            if (!string.IsNullOrWhiteSpace(procedure.BodySource))
            {
                sb.AppendLine(procedure.BodySource.Trim());
            }

            sb.AppendLine(";");
            return sb.ToString();
        }
    }
}
