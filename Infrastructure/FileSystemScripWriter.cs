

namespace DbMetaTool.Infrastructure
{
    /// <summary>
    /// Odpowiada za zapis skryptów SQL do plików na dysku.
    /// </summary>
    internal sealed class FileSystemScriptWriter
    {
        private readonly string _outputDirectory;

        ///<submit>
        /// Inicjalizuje nowy obiekt odpowiedzialny za zapis skryptów SQL
        /// do wskazanego katalogu.
        ///
        /// <parameter name="outputDirectory">
        /// Katalog, w którym będą zapisywane pliki .sql.
        /// </parameter>
        ///
        /// <returns>
        /// Nowa instancja klasy <see cref="FileSystemScriptWriter"/>.
        /// </returns>
        ///
        /// <exception cref="ArgumentNullException">
        /// Rzucany, gdy outputDirectory jest null.
        /// </exception>
        ///</submit>
        public FileSystemScriptWriter(string outputDirectory)
        {
            _outputDirectory = outputDirectory ?? throw new ArgumentNullException(nameof(outputDirectory));
        }

        ///<submit>
        /// Zapisuje skrypt domeny do pliku o nazwie `{domena}.domain.sql`.
        ///
        /// <parameter name="domainName">
        /// Nazwa domeny, która posłuży do wygenerowania nazwy pliku.
        /// </parameter>
        /// <parameter name="scriptContent">
        /// Treść skryptu SQL definiującego domenę.
        /// </parameter>
        ///
        /// <returns>
        /// Brak – metoda nie zwraca wartości.
        /// </returns>
        ///
        /// <exception cref="IOException">
        /// Rzucany, gdy zapis do pliku nie powiedzie się.
        /// </exception>
        ///</submit>
        public void WriteDomain(string domainName, string scriptContent)
        {
            var fileName = $"{SanitizeFileName(domainName)}.domain.sql";
            WriteFile(fileName, scriptContent);
        }

        ///<submit>
        /// Zapisuje skrypt tabeli do pliku o nazwie `{tabela}.table.sql`.
        ///
        /// <parameter name="tableName">
        /// Nazwa tabeli, wykorzystywana do utworzenia nazwy pliku.
        /// </parameter>
        /// <parameter name="scriptContent">
        /// Treść skryptu SQL tworzącego tabelę.
        /// </parameter>
        ///
        /// <returns>
        /// Brak – metoda nie zwraca wartości.
        /// </returns>
        ///
        /// <exception cref="IOException">
        /// Rzucany, gdy zapis do pliku nie powiedzie się.
        /// </exception>
        ///</submit>
        public void WriteTable(string tableName, string scriptContent)
        {
            var fileName = $"{SanitizeFileName(tableName)}.table.sql";
            WriteFile(fileName, scriptContent);
        }

        ///<submit>
        /// Zapisuje skrypt procedury do pliku o nazwie `{procedura}.procedure.sql`.
        ///
        /// <parameter name="procedureName">
        /// Nazwa procedury, która posłuży do utworzenia nazwy pliku.
        /// </parameter>
        /// <parameter name="scriptContent">
        /// Skrypt SQL definiujący lub modyfikujący procedurę.
        /// </parameter>
        ///
        /// <returns>
        /// Brak – metoda nie zwraca wartości.
        /// </returns>
        ///
        /// <exception cref="IOException">
        /// Rzucany, gdy zapis do pliku nie powiedzie się.
        /// </exception>
        ///</submit>
        public void WriteProcedure(string procedureName, string scriptContent)
        {
            var fileName = $"{SanitizeFileName(procedureName)}.procedure.sql";
            WriteFile(fileName, scriptContent);
        }

        ///<submit>
        /// Zapisuje treść skryptu SQL do pliku w katalogu wyjściowym.
        /// Tworzy katalog, jeśli nie istnieje.
        ///
        /// <parameter name="fileName">
        /// Nazwa pliku (bez ścieżki), w którym ma zostać zapisany skrypt.
        /// </parameter>
        /// <parameter name="content">
        /// Treść skryptu SQL do zapisania.
        /// </parameter>
        ///
        /// <returns>
        /// Brak – metoda nie zwraca wartości.
        /// </returns>
        ///
        /// <exception cref="IOException">
        /// Rzucany, gdy zapis pliku się nie powiedzie.
        /// </exception>
        ///</submit>
        private void WriteFile(string fileName, string content)
        {
            try
            {
                Directory.CreateDirectory(_outputDirectory);
                var path = Path.Combine(_outputDirectory, fileName);
                File.WriteAllText(path, content ?? string.Empty);
            }
            catch (Exception ex)
            {
                throw new IOException($"Nie udało się zapisać pliku skryptu: {fileName}", ex);
            }
        }

        ///<submit>
        /// Usuwa z nazwy pliku znaki niedozwolone w systemie plików,
        /// zastępując je podkreśleniem ('_').
        ///
        /// <parameter name="name">
        /// Nazwa logiczna obiektu (np. nazwa tabeli lub procedury),
        /// która ma zostać użyta jako część nazwy pliku.
        /// </parameter>
        ///
        /// <returns>
        /// Nazwa przekształcona do bezpiecznego formatu do użycia jako nazwa pliku.
        /// </returns>
        ///</submit>
        private static string SanitizeFileName(string name)
        {
            foreach (var c in Path.GetInvalidFileNameChars())
            {
                name = name.Replace(c, '_');
            }

            return name;
        }
    }
}
