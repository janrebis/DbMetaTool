using static DbMetaTool.Infrastructure.Firebird.FirebaseDbBuilder;
using static DbMetaTool.Infrastructure.Firebird.FirebirdHelpers;

namespace DbMetaTool.Infrastructure.Firebird
{
        /// <summary>
        /// Fasada infrastruktury – udostępnia proste metody do budowy, eksportu
        /// i aktualizacji bazy danych Firebird na podstawie skryptów SQL.
        /// </summary>
        public static class FirebirdService
        {
            ///<submit>
            /// Buduje nową bazę danych Firebird na podstawie skryptów SQL w katalogu.
            /// Tworzy nową bazę (jeśli plik nie istnieje) i wykonuje skrypty na tej bazie.
            ///
            /// <parameter name="databasePathOrDirectory">
            /// Ścieżka do pliku bazy danych lub katalog, w którym baza ma zostać utworzona.
            /// </parameter>
            /// <parameter name="scriptsDirectory">
            /// Katalog zawierający skrypty SQL (.sql), które zostaną wykonane na świeżej bazie.
            /// </parameter>
            ///
            /// <returns>
            /// Brak – metoda nie zwraca wartości.
            /// </returns>
            ///
            /// <exception cref="ArgumentNullException">
            /// Rzucany, gdy któryś z parametrów jest null.
            /// </exception>
            /// <exception cref="DirectoryNotFoundException">
            /// Rzucany, gdy katalog skryptów nie istnieje.
            /// </exception>
            ///</submit>
            public static void Build(string databasePathOrDirectory, string scriptsDirectory)
            {
                if (databasePathOrDirectory is null)
                    throw new ArgumentNullException(nameof(databasePathOrDirectory));
                if (scriptsDirectory is null)
                    throw new ArgumentNullException(nameof(scriptsDirectory));

                if (!Directory.Exists(scriptsDirectory))
                    throw new DirectoryNotFoundException($"Katalog skryptów nie istnieje: {scriptsDirectory}");

                var dbPath = DatabasePathHelper.NormalizeDatabasePath(databasePathOrDirectory);
                Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

                var connectionString = FirebirdConnectionStringFactory.CreateLocalConnectionString(dbPath);

                var builder = new FirebirdDatabaseBuilder(connectionString);
                builder.CreateEmptyDatabase();
                builder.ApplyScriptsFromDirectory(scriptsDirectory);
            }

            ///<submit>
            /// Eksportuje metadane (domeny, tabele, procedury) z istniejącej bazy danych Firebird
            /// do osobnych plików SQL w katalogu wyjściowym.
            ///
            /// <parameter name="connectionString">
            /// Connection string do istniejącej bazy danych Firebird.
            /// </parameter>
            /// <parameter name="outputDirectory">
            /// Katalog, do którego zostaną zapisane wygenerowane pliki .sql.
            /// Jeśli katalog nie istnieje, zostanie utworzony.
            /// </parameter>
            ///
            /// <returns>
            /// Brak – metoda nie zwraca wartości.
            /// </returns>
            ///
            /// <exception cref="ArgumentNullException">
            /// Rzucany, gdy któryś z parametrów jest null.
            /// </exception>
            /// <exception cref="IOException">
            /// Rzucany, gdy nie uda się utworzyć katalogu wyjściowego lub zapisać pliku.
            /// </exception>
            ///</submit>
            public static void Export(string connectionString, string outputDirectory)
            {
                if (connectionString is null)
                    throw new ArgumentNullException(nameof(connectionString));
                if (outputDirectory is null)
                    throw new ArgumentNullException(nameof(outputDirectory));

                try
                {
                    Directory.CreateDirectory(outputDirectory);
                }
                catch (Exception ex)
                {
                    throw new IOException($"Nie udało się utworzyć katalogu wyjściowego: {outputDirectory}", ex);
                }

                var metadataReader = new FirebirdMetadataReader(connectionString);
                var scriptGenerator = new SqlScriptGenerator();
                var writer = new FileSystemScriptWriter(outputDirectory);

                var domains = metadataReader.GetDomains();
                var tables = metadataReader.GetTables();
                var procedures = metadataReader.GetProcedures();

                foreach (var domain in domains)
                {
                    var script = scriptGenerator.GenerateDomainScript(domain);
                    writer.WriteDomain(domain.Name, script);
                }

                foreach (var table in tables)
                {
                    var script = scriptGenerator.GenerateTableScript(table);
                    writer.WriteTable(table.Name, script);
                }

                foreach (var procedure in procedures)
                {
                    var script = scriptGenerator.GenerateProcedureScript(procedure);
                    writer.WriteProcedure(procedure.Name, script);
                }
            }

            ///<submit>
            /// Aktualizuje istniejącą bazę danych Firebird wykonując skrypty SQL
            /// z podanego katalogu w ustalonej kolejności (domeny, tabele, procedury).
            ///
            /// <parameter name="connectionString">
            /// Connection string do istniejącej bazy danych Firebird.
            /// </parameter>
            /// <parameter name="scriptsDirectory">
            /// Katalog zawierający pliki SQL, które mają zostać wykonane na bazie.
            /// </parameter>
            ///
            /// <returns>
            /// Brak – metoda nie zwraca wartości.
            /// </returns>
            ///
            /// <exception cref="ArgumentNullException">
            /// Rzucany, gdy któryś z parametrów jest null.
            /// </exception>
            /// <exception cref="DirectoryNotFoundException">
            /// Rzucany, gdy katalog skryptów nie istnieje.
            /// </exception>
            ///</submit>
            public static void Update(string connectionString, string scriptsDirectory)
            {
                if (connectionString is null)
                    throw new ArgumentNullException(nameof(connectionString));
                if (scriptsDirectory is null)
                    throw new ArgumentNullException(nameof(scriptsDirectory));

                if (!Directory.Exists(scriptsDirectory))
                    throw new DirectoryNotFoundException($"Katalog skryptów nie istnieje: {scriptsDirectory}");

                var updater = new FirebirdDatabaseUpdater(connectionString);
                updater.ApplyScriptsFromDirectory(scriptsDirectory);
            }
        }
    }