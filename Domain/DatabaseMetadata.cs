
namespace DbMetaTool.Domain
{
    /// <summary>
    /// Definicja domeny użytkownika w bazie danych Firebird.
    /// </summary>
    public sealed class DomainDefinition
    {
        public string Name { get; }
        public string DataType { get; }
        public bool NotNull { get; }
        public string? DefaultSource { get; }

        ///<submit>
        /// Inicjalizuje nową definicję domeny użytkownika.
        ///
        /// <parameter name="name">
        /// Nazwa domeny w bazie danych.
        /// </parameter>
        /// <parameter name="dataType">
        /// Tekstowa reprezentacja typu SQL (np. VARCHAR(50), INTEGER).
        /// </parameter>
        /// <parameter name="notNull">
        /// Informacja, czy domena wymusza NOT NULL.
        /// </parameter>
        /// <parameter name="defaultSource">
        /// Tekst źródłowy domyślnej wartości, np. 'DEFAULT 0',
        /// lub null, jeśli brak wartości domyślnej.
        /// </parameter>
        ///
        /// <returns>
        /// Nowa instancja klasy <see cref="DomainDefinition"/>.
        /// </returns>
        ///
        /// <exception cref="ArgumentNullException">
        /// Rzucany, gdy name lub dataType są null.
        /// </exception>
        ///</submit>
        public DomainDefinition(string name, string dataType, bool notNull, string? defaultSource)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            DataType = dataType ?? throw new ArgumentNullException(nameof(dataType));
            NotNull = notNull;
            DefaultSource = defaultSource;
        }
    }

    /// <summary>
    /// Definicja pojedynczej kolumny w tabeli.
    /// </summary>
    public sealed class ColumnDefinition
    {
        public string Name { get; }
        public string? DomainName { get; }
        public string DataType { get; }
        public bool NotNull { get; }
        public string? DefaultSource { get; }

        ///<submit>
        /// Inicjalizuje nową definicję kolumny tabeli.
        ///
        /// <parameter name="name">
        /// Nazwa kolumny w tabeli.
        /// </parameter>
        /// <parameter name="domainName">
        /// Nazwa domeny, jeśli kolumna się do niej odwołuje,
        /// lub null, jeśli typ jest zdefiniowany bezpośrednio.
        /// </parameter>
        /// <parameter name="dataType">
        /// Tekstowa reprezentacja typu SQL kolumny.
        /// </parameter>
        /// <parameter name="notNull">
        /// Informacja, czy kolumna wymusza NOT NULL.
        /// </parameter>
        /// <parameter name="defaultSource">
        /// Tekst źródłowy domyślnej wartości kolumny,
        /// np. 'DEFAULT CURRENT_TIMESTAMP', lub null.
        /// </parameter>
        ///
        /// <returns>
        /// Nowa instancja klasy <see cref="ColumnDefinition"/>.
        /// </returns>
        ///
        /// <exception cref="ArgumentNullException">
        /// Rzucany, gdy name lub dataType są null.
        /// </exception>
        ///</submit>
        public ColumnDefinition(
            string name,
            string? domainName,
            string dataType,
            bool notNull,
            string? defaultSource)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            DomainName = domainName;
            DataType = dataType ?? throw new ArgumentNullException(nameof(dataType));
            NotNull = notNull;
            DefaultSource = defaultSource;
        }
    }

    /// <summary>
    /// Definicja tabeli użytkownika (bez indeksów, constraintów itp.).
    /// </summary>
    public sealed class TableDefinition
    {
        public string Name { get; }
        public IReadOnlyList<ColumnDefinition> Columns { get; }

        ///<submit>
        /// Inicjalizuje nową definicję tabeli wraz z listą jej kolumn.
        ///
        /// <parameter name="name">
        /// Nazwa tabeli w bazie danych.
        /// </parameter>
        /// <parameter name="columns">
        /// Kolekcja definicji kolumn należących do tabeli.
        /// </parameter>
        ///
        /// <returns>
        /// Nowa instancja klasy <see cref="TableDefinition"/>.
        /// </returns>
        ///
        /// <exception cref="ArgumentNullException">
        /// Rzucany, gdy name lub columns są null.
        /// </exception>
        ///</submit>
        public TableDefinition(string name, IReadOnlyList<ColumnDefinition> columns)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Columns = columns ?? throw new ArgumentNullException(nameof(columns));
        }
    }

    /// <summary>
    /// Definicja parametru procedury (IN/OUT).
    /// </summary>
    public sealed class ProcedureParameterDefinition
    {
        public string Name { get; }
        public string? DomainName { get; }
        public string DataType { get; }

        ///<submit>
        /// Inicjalizuje definicję pojedynczego parametru procedury.
        ///
        /// <parameter name="name">
        /// Nazwa parametru procedury.
        /// </parameter>
        /// <parameter name="domainName">
        /// Opcjonalna nazwa domeny, jeśli parametr korzysta z domeny.
        /// </parameter>
        /// <parameter name="dataType">
        /// Tekstowy typ SQL, jeśli nie korzysta z domeny.
        /// </parameter>
        ///
        /// <returns>
        /// Nowa instancja klasy <see cref="ProcedureParameterDefinition"/>.
        /// </returns>
        ///
        /// <exception cref="ArgumentNullException">
        /// Rzucany, gdy name lub dataType są null.
        /// </exception>
        ///</submit>
        public ProcedureParameterDefinition(string name, string? domainName, string dataType)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            DomainName = domainName;
            DataType = dataType ?? throw new ArgumentNullException(nameof(dataType));
        }
    }

    /// <summary>
    /// Definicja procedury składowanej (bez triggerów itp.).
    /// </summary>
    public sealed class ProcedureDefinition
    {
        public string Name { get; }
        public IReadOnlyList<ProcedureParameterDefinition> InputParameters { get; }
        public IReadOnlyList<ProcedureParameterDefinition> OutputParameters { get; }
        public string BodySource { get; }

        ///<submit>
        /// Inicjalizuje nową definicję procedury składowanej.
        ///
        /// <parameter name="name">
        /// Nazwa procedury w bazie danych.
        /// </parameter>
        /// <parameter name="inputParameters">
        /// Kolekcja parametrów wejściowych (IN).
        /// </parameter>
        /// <parameter name="outputParameters">
        /// Kolekcja parametrów wyjściowych (OUT).
        /// </parameter>
        /// <parameter name="bodySource">
        /// Tekst źródłowy ciała procedury, np. blok AS BEGIN ... END.
        /// </parameter>
        ///
        /// <returns>
        /// Nowa instancja klasy <see cref="ProcedureDefinition"/>.
        /// </returns>
        ///
        /// <exception cref="ArgumentNullException">
        /// Rzucany, gdy name, inputParameters, outputParameters lub bodySource są null.
        /// </exception>
        ///</submit>
        public ProcedureDefinition(
            string name,
            IReadOnlyList<ProcedureParameterDefinition> inputParameters,
            IReadOnlyList<ProcedureParameterDefinition> outputParameters,
            string bodySource)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            InputParameters = inputParameters ?? throw new ArgumentNullException(nameof(inputParameters));
            OutputParameters = outputParameters ?? throw new ArgumentNullException(nameof(outputParameters));
            BodySource = bodySource ?? throw new ArgumentNullException(nameof(bodySource));
        }
    }
}