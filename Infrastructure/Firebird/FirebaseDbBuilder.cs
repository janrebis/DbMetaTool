using FirebirdSql.Data.FirebirdClient;

namespace DbMetaTool.Infrastructure.Firebird
{
    internal class FirebaseDbBuilder
    {
        /// <summary>
        /// Odpowiada za utworzenie nowej bazy danych Firebird
        /// i zasilenie jej skryptami SQL.
        /// </summary>
        internal sealed class FirebirdDatabaseBuilder
        {
            private readonly string _connectionString;

            ///<submit>
            /// Tworzy nową instancję buildera bazy danych, korzystając z podanego
            /// connection stringa Firebird.
            ///
            /// <parameter name="connectionString">
            /// Connection string do bazy Firebird, która ma zostać utworzona
            /// i/lub zasilona skryptami.
            /// </parameter>
            ///
            /// <returns>
            /// Nowa instancja klasy <see cref="FirebirdDatabaseBuilder"/>.
            /// </returns>
            ///
            /// <exception cref="ArgumentNullException">
            /// Rzucany, gdy connectionString jest null.
            /// </exception>
            ///</submit>
            public FirebirdDatabaseBuilder(string connectionString)
            {
                _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
            }

            ///<submit>
            /// Tworzy pustą bazę danych Firebird na podstawie connection stringa.
            /// Jeśli plik bazy już istnieje, rzuca wyjątek, aby uniknąć nadpisania.
            ///
            /// <returns>
            /// Brak – metoda nie zwraca wartości.
            /// </returns>
            ///
            /// <exception cref="InvalidOperationException">
            /// Rzucany, gdy plik bazy danych już istnieje.
            /// </exception>
            ///</submit>
            public void CreateEmptyDatabase()
            {
                var builder = new FbConnectionStringBuilder(_connectionString);
                var dbPath = builder.Database;

                if (File.Exists(dbPath))
                {
                    throw new InvalidOperationException($"Plik bazy danych już istnieje: {dbPath}");
                }

                FbConnection.CreateDatabase(_connectionString);
            }

            ///<submit>
            /// Odczytuje wszystkie skrypty SQL z podanego katalogu i wykonuje je
            /// na nowo utworzonej bazie danych.
            /// Skrypty są wykonywane w kolejności:
            /// 1. *.domain.sql
            /// 2. *.table.sql
            /// 3. *.procedure.sql
            /// 4. pozostałe *.sql
            ///
            /// <parameter name="scriptsDirectory">
            /// Katalog zawierający pliki SQL do wykonania.
            /// </parameter>
            ///
            /// <returns>
            /// Brak – metoda nie zwraca wartości.
            /// </returns>
            ///
            /// <exception cref="DirectoryNotFoundException">
            /// Rzucany, gdy katalog skryptów nie istnieje.
            /// </exception>
            ///</submit>
            public void ApplyScriptsFromDirectory(string scriptsDirectory)
            {
                if (!Directory.Exists(scriptsDirectory))
                    throw new DirectoryNotFoundException($"Katalog skryptów nie istnieje: {scriptsDirectory}");

                var domainFiles = Directory.GetFiles(scriptsDirectory, "*.domain.sql", SearchOption.TopDirectoryOnly)
                                           .OrderBy(f => f, StringComparer.OrdinalIgnoreCase);
                var tableFiles = Directory.GetFiles(scriptsDirectory, "*.table.sql", SearchOption.TopDirectoryOnly)
                                          .OrderBy(f => f, StringComparer.OrdinalIgnoreCase);
                var procedureFiles = Directory.GetFiles(scriptsDirectory, "*.procedure.sql", SearchOption.TopDirectoryOnly)
                                              .OrderBy(f => f, StringComparer.OrdinalIgnoreCase);

                var otherSqlFiles = Directory.GetFiles(scriptsDirectory, "*.sql", SearchOption.TopDirectoryOnly)
                                             .Where(f =>
                                                 !f.EndsWith(".domain.sql", StringComparison.OrdinalIgnoreCase) &&
                                                 !f.EndsWith(".table.sql", StringComparison.OrdinalIgnoreCase) &&
                                                 !f.EndsWith(".procedure.sql", StringComparison.OrdinalIgnoreCase))
                                             .OrderBy(f => f, StringComparer.OrdinalIgnoreCase);

                using var connection = new FbConnection(_connectionString);
                connection.Open();

                foreach (var file in domainFiles.Concat(tableFiles).Concat(procedureFiles).Concat(otherSqlFiles))
                {
                    ExecuteScriptFile(connection, file);
                }
            }

            ///<submit>
            /// Wczytuje zawartość pojedynczego pliku SQL i wykonuje ją
            /// na wskazanym połączeniu do bazy Firebird.
            ///
            /// <parameter name="connection">
            /// Otwarte połączenie do bazy danych Firebird.
            /// </parameter>
            /// <parameter name="filePath">
            /// Pełna ścieżka do pliku SQL, który ma zostać wykonany.
            /// </parameter>
            ///
            /// <returns>
            /// Brak – metoda nie zwraca wartości.
            /// </returns>
            ///
            /// <exception cref="IOException">
            /// Rzucany, gdy nie uda się odczytać pliku SQL.
            /// </exception>
            /// <exception cref="FbException">
            /// Rzucany, gdy wykonanie skryptu SQL zakończy się błędem.
            /// </exception>
            ///</submit>
            private static void ExecuteScriptFile(FbConnection connection, string filePath)
            {
                string script;
                try
                {
                    script = File.ReadAllText(filePath);
                }
                catch (Exception ex)
                {
                    throw new IOException($"Nie udało się odczytać pliku skryptu: {filePath}", ex);
                }

                try
                {
                    using var cmd = new FbCommand(script, connection);
                    cmd.ExecuteNonQuery();
                }
                catch (FbException ex)
                {
                    throw new Exception($"Błąd podczas wykonywania skryptu: {filePath}", ex);
                }
            }
        }

        /// <summary>
        /// Aktualizuje istniejącą bazę danych na podstawie skryptów SQL.
        /// </summary>
        internal sealed class FirebirdDatabaseUpdater
        {
            private readonly string _connectionString;

            ///<submit>
            /// Tworzy nową instancję obiektu odpowiedzialnego za aktualizację
            /// istniejącej bazy danych.
            ///
            /// <parameter name="connectionString">
            /// Connection string do bazy Firebird, która ma zostać zaktualizowana.
            /// </parameter>
            ///
            /// <returns>
            /// Nowa instancja klasy <see cref="FirebirdDatabaseUpdater"/>.
            /// </returns>
            ///
            /// <exception cref="ArgumentNullException">
            /// Rzucany, gdy connectionString jest null.
            /// </exception>
            ///</submit>
            public FirebirdDatabaseUpdater(string connectionString)
            {
                _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
            }

            ///<submit>
            /// Wykonuje wszystkie skrypty SQL z podanego katalogu na istniejącej bazie.
            /// Stosuje tę samą kolejność co przy budowaniu bazy:
            /// domeny, tabele, procedury, pozostałe pliki.
            ///
            /// <parameter name="scriptsDirectory">
            /// Katalog zawierający pliki SQL.
            /// </parameter>
            ///
            /// <returns>
            /// Brak – metoda nie zwraca wartości.
            /// </returns>
            ///
            /// <exception cref="DirectoryNotFoundException">
            /// Rzucany, gdy katalog skryptów nie istnieje.
            /// </exception>
            ///</submit>
            public void ApplyScriptsFromDirectory(string scriptsDirectory)
            {
                if (!Directory.Exists(scriptsDirectory))
                    throw new DirectoryNotFoundException($"Katalog skryptów nie istnieje: {scriptsDirectory}");

                var domainFiles = Directory.GetFiles(scriptsDirectory, "*.domain.sql", SearchOption.TopDirectoryOnly)
                                           .OrderBy(f => f, StringComparer.OrdinalIgnoreCase);
                var tableFiles = Directory.GetFiles(scriptsDirectory, "*.table.sql", SearchOption.TopDirectoryOnly)
                                          .OrderBy(f => f, StringComparer.OrdinalIgnoreCase);
                var procedureFiles = Directory.GetFiles(scriptsDirectory, "*.procedure.sql", SearchOption.TopDirectoryOnly)
                                              .OrderBy(f => f, StringComparer.OrdinalIgnoreCase);

                var otherSqlFiles = Directory.GetFiles(scriptsDirectory, "*.sql", SearchOption.TopDirectoryOnly)
                                             .Where(f =>
                                                 !f.EndsWith(".domain.sql", StringComparison.OrdinalIgnoreCase) &&
                                                 !f.EndsWith(".table.sql", StringComparison.OrdinalIgnoreCase) &&
                                                 !f.EndsWith(".procedure.sql", StringComparison.OrdinalIgnoreCase))
                                             .OrderBy(f => f, StringComparer.OrdinalIgnoreCase);

                using var connection = new FbConnection(_connectionString);
                connection.Open();

                foreach (var file in domainFiles.Concat(tableFiles).Concat(procedureFiles).Concat(otherSqlFiles))
                {
                    ExecuteScriptFile(connection, file);
                }
            }

            ///<submit>
            /// Wczytuje zawartość pliku SQL i wykonuje ją na istniejącej bazie danych.
            /// Zawija błędy IO oraz błędy Firebird w czytelniejsze wyjątki.
            ///
            /// <parameter name="connection">
            /// Otwarte połączenie do istniejącej bazy Firebird.
            /// </parameter>
            /// <parameter name="filePath">
            /// Ścieżka do pliku SQL.
            /// </parameter>
            ///
            /// <returns>
            /// Brak – metoda nie zwraca wartości.
            /// </returns>
            ///
            /// <exception cref="IOException">
            /// Rzucany, gdy nie uda się odczytać pliku SQL.
            /// </exception>
            /// <exception cref="FbException">
            /// Rzucany, gdy wykonanie skryptu SQL zakończy się błędem.
            /// </exception>
            ///</submit>
            private static void ExecuteScriptFile(FbConnection connection, string filePath)
            {
                string script;
                try
                {
                    script = File.ReadAllText(filePath);
                }
                catch (Exception ex)
                {
                    throw new IOException($"Nie udało się odczytać pliku skryptu: {filePath}", ex);
                }

                try
                {
                    using var cmd = new FbCommand(script, connection);
                    cmd.ExecuteNonQuery();
                }
                catch (FbException ex)
                {
                    throw new Exception($"Błąd podczas wykonywania skryptu: {filePath}", ex);
                }
            }
        }
    }
}
