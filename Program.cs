using DbMetaTool.Infrastructure.Firebird;

namespace DbMetaTool
{
    // Klasa Program wywołuje logikę z warstwy Infrastruktury
    public static class Program
    {
        public static int Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Użycie:");
                Console.WriteLine("  build-db --db-dir <ścieżka_do_fdb_lub_katalog>");
                Console.WriteLine("  export-scripts --connection-string <connStr> --output-dir <ścieżka>");
                Console.WriteLine("  update-db --connection-string <connStr> --scripts-dir <ścieżka>");
                return 1;
            }

            try
            {
                var command = args[0].ToLowerInvariant();

                switch (command)
                {
                    case "build-db":
                        string dbPath = GetArgValue(args, "--db-dir");
                        string scriptsDir = GetArgValue(args, "--scripts-dir");
                        BuildDatabase(dbPath, scriptsDir);
                        Console.WriteLine("Baza danych została zbudowana pomyślnie.");
                        return 0;

                    case "export-scripts":
                        string connStr = GetArgValue(args, "--connection-string");
                        string outputDir = GetArgValue(args, "--output-dir");
                        ExportScripts(connStr, outputDir);
                        Console.WriteLine("Skrypty zostały wyeksportowane pomyślnie.");
                        return 0;

                    case "update-db":
                        string connStrUpdate = GetArgValue(args, "--connection-string");
                        string scriptsDirUpdate = GetArgValue(args, "--scripts-dir");
                        UpdateDatabase(connStrUpdate, scriptsDirUpdate);
                        Console.WriteLine("Baza danych została zaktualizowana pomyślnie.");
                        return 0;

                    default:
                        Console.WriteLine($"Nieznane polecenie: {command}");
                        return 1;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Błąd: " + ex.Message);
                return -1;
            }
        }

        ///<submit>
        ///</submit>
        private static string GetArgValue(string[] args, string name)
        {
            int idx = Array.IndexOf(args, name);
            if (idx == -1 || idx + 1 >= args.Length)
                throw new ArgumentException($"Brak wymaganego parametru {name}");
            return args[idx + 1];
        }

        // Metody publiczne, wywołujące FirebirdService

        ///<submit>
        ///</submit>
        public static void BuildDatabase(string databasePath, string scriptsDirectory)
        {
            FirebirdService.Build(databasePath, scriptsDirectory);
        }

        ///<submit>
        ///</submit>
        public static void ExportScripts(string connectionString, string outputDirectory)
        {
            FirebirdService.Export(connectionString, outputDirectory);
        }

        ///<submit>
        ///</submit>
        public static void UpdateDatabase(string connectionString, string scriptsDirectory)
        {
            FirebirdService.Update(connectionString, scriptsDirectory);
        }
    }
}