namespace DbMetaTool.Infrastructure.Sql
{
    /// <summary>
    /// Pomocnicza klasa zamieniająca typy wewnętrzne Firebirda
    /// na tekstowe typy SQL używane w skryptach.
    /// </summary>
    internal static class SqlTypeFormatter
    {
        ///<submit>
        /// Konwertuje typ wewnętrzny Firebirda oraz powiązane parametry (długość,
        /// precyzja, skala) na tekstowy typ SQL używany w CREATE TABLE / CREATE DOMAIN.
        ///
        /// <parameter name="fieldType">
        /// Nazwa typu wewnętrznego Firebirda (np. VARYING, TEXT, SHORT, LONG, DOUBLE).
        /// </parameter>
        /// <parameter name="length">
        /// Długość pola (np. dla VARCHAR, CHAR) lub null, jeśli nie dotyczy.
        /// </parameter>
        /// <parameter name="precision">
        /// Precyzja numeryczna (dla typów liczbowych) lub null, jeśli nie dotyczy.
        /// </parameter>
        /// <parameter name="scale">
        /// Skala (liczba miejsc po przecinku) dla typów liczbowych lub null.
        /// </parameter>
        ///
        /// <returns>
        /// Łańcuch znaków z typem SQL (np. VARCHAR(50), INTEGER, BIGINT).
        /// W przypadku nieznanego typu zwraca oryginalną nazwę typu (uppercase).
        /// </returns>
        ///</submit>
        public static string FormatType(string fieldType, int? length, int? precision, int? scale)
        {
            if (string.IsNullOrWhiteSpace(fieldType))
                return "BLOB";

            var type = fieldType.Trim().ToUpperInvariant();

            switch (type)
            {
                case "VARYING":
                    return length.HasValue ? $"VARCHAR({length.Value})" : "VARCHAR(100)";

                case "TEXT":
                    return length.HasValue ? $"CHAR({length.Value})" : "CHAR(1)";

                case "SHORT":
                    return "SMALLINT";

                case "LONG":
                    return "INTEGER";

                case "INT64":
                    return "BIGINT";

                case "DOUBLE":
                    return "DOUBLE PRECISION";

                case "FLOAT":
                    return "FLOAT";

                case "DATE":
                    return "DATE";

                case "TIME":
                    return "TIME";

                case "TIMESTAMP":
                    return "TIMESTAMP";

                case "BLOB":
                    return "BLOB";

                default:
                    return type;
            }
        }
    }
}
