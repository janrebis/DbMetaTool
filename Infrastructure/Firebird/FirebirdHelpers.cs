using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FirebirdSql.Data.FirebirdClient;

namespace DbMetaTool.Infrastructure.Firebird
{
    public class FirebirdHelpers
    {
        /// <summary>
        /// Pomocnicze metody związane ze ścieżką do pliku bazy danych.
        /// </summary>
        internal static class DatabasePathHelper
        {
            private const string DefaultFileName = "database.fdb";

            ///<submit>
            /// Normalizuje ścieżkę bazy danych.
            /// Jeśli przekazano katalog, tworzy go (jeśli nie istnieje)
            /// i dokleja domyślną nazwę pliku bazy.
            /// Jeśli przekazano ścieżkę do pliku, upewnia się, że katalog istnieje.
            ///
            /// <parameter name="pathOrDirectory">
            /// Ścieżka do katalogu lub do pliku bazy danych.
            /// </parameter>
            ///
            /// <returns>
            /// Pełna ścieżka do pliku bazy danych (z rozszerzeniem .fdb lub innym).
            /// </returns>
            ///
            /// <exception cref="ArgumentException">
            /// Rzucany, gdy ścieżka jest pusta lub zawiera tylko białe znaki.
            /// </exception>
            ///</submit>
            public static string NormalizeDatabasePath(string pathOrDirectory)
            {
                if (string.IsNullOrWhiteSpace(pathOrDirectory))
                    throw new ArgumentException("Ścieżka do bazy nie może być pusta.", nameof(pathOrDirectory));

                // Jeśli istnieje katalog o tej nazwie lub nie ma rozszerzenia – traktujemy jako katalog.
                if (Directory.Exists(pathOrDirectory) || string.IsNullOrEmpty(Path.GetExtension(pathOrDirectory)))
                {
                    Directory.CreateDirectory(pathOrDirectory);
                    return Path.Combine(pathOrDirectory, DefaultFileName);
                }

                var directory = Path.GetDirectoryName(pathOrDirectory);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                return pathOrDirectory;
            }
        }

        /// <summary>
        /// Fabryka connection stringów do lokalnej bazy Firebird.
        /// </summary>
        internal static class FirebirdConnectionStringFactory
        {
            ///<submit>
            /// Tworzy connection string Firebird dla bazy znajdującej się
            /// pod wskazaną ścieżką pliku.
            /// Zakłada lokalny serwer (localhost) oraz standardowego użytkownika SYSDBA.
            ///
            /// <parameter name="databasePath">
            /// Ścieżka do pliku bazy danych (.fdb).
            /// </parameter>
            ///
            /// <returns>
            /// Tekstowy connection string gotowy do użycia z <see cref="FbConnection"/>.
            /// </returns>
            ///
            /// <exception cref="ArgumentException">
            /// Rzucany, gdy databasePath jest pusty lub zawiera tylko białe znaki.
            /// </exception>
            ///</submit>
            public static string CreateLocalConnectionString(string databasePath)
            {
                if (string.IsNullOrWhiteSpace(databasePath))
                    throw new ArgumentException("Ścieżka do bazy nie może być pusta.", nameof(databasePath));

                var builder = new FbConnectionStringBuilder
                {
                    Database = databasePath,
                    UserID = "sysdba",
                    Password = "masterkey",
                    DataSource = "localhost",
                    Charset = "UTF8",
                    ServerType = FbServerType.Default
                };

                return builder.ToString();
            }
        }
    }
}
