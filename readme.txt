1. Opis za³o¿eñ projektu

DbMetaTool to konsolowa aplikacja .NET 8.0 s³u¿¹ca do:

- budowania nowej bazy danych Firebird 5.0 ze skryptów metadanych,
- eksportowania metadanych istniej¹cej bazy do plików .sql,
- aktualizacji struktury istniej¹cej bazy na podstawie wygenerowanych skryptów.
- Aplikacja wspiera uproszczony zakres metadanych:
	* Domeny 
	* Tabele 
	* Procedury

Aplikacja nie obs³uguje triggerów, constraints czy indeksów — zgodnie z wymaganiami zadania.

2. Opis architektury
Projekt przestrzega zasad rozdzielenia odpowiedzialnoœci:

- Program.cs — logika CLI, interpretacja argumentów
    - Infrastructure:
        * FirebirdService — g³ówna fasada logiki
        * MetadataReader — odczyt metadanych z bazy
        * SqlScriptGenerator — generowanie skryptów SQL
        * ScriptExecutor — wykonywanie skryptów SQL na bazie
        * DatabaseBuilder — tworzenie pustej bazy i wykonanie skryptów

    - Domain:
        * klasy opisuj¹ce domeny, tabele, kolumny, procedury

Dziêki temu ³atwo mo¿na wymieniæ backend SQL lub rozszerzyæ logikê.

3. Instrukcja u¿ycia
    
    3.1 Sklonowanie repozytorium
        git clone <URL_DO_REPOZYTORIUM>
        cd <folder_projektu>
    
    3.2 Zbudowanie aplikacji
        dotnet build -c Release

    3.3. Wywo³anie eksportu metadanych
        dotnet run --project . -- export-scripts `
        --connection-string "Data Source=localhost;Port=3050;Database=C:\ŒCIE¯KA_DO_BAZY\MOJA_BAZA.FDB;User ID=SYSDBA;Password=masterkey;Charset=UTF8" `
        --output-dir "C:\ŒCIE¯KA_DO_FOLDERU_EXPORTU"

    3.4 Zbudowanie nowej bazy ze skryptów
         dotnet run --project . -- build-db `
        --db-dir "C:\ŒCIE¯KA_DO_NOWEJ_BAZY" `
        --scripts-dir "C:\ŒCIE¯KA_DO_FOLDERU_EXPORTU"

    3.5 Aktualizacja istniej¹cej bazy ze skryptów
         dotnet run --project . -- update-db `
        --connection-string "Data Source=localhost;Port=3050;Database=C:\ŒCIE¯KA_DO_NOWEJ_BAZY\database.fdb;User ID=SYSDBA;Password=masterkey;Charset=UTF8" `
        --scripts-dir "C:\ŒCIE¯KA_DO_FOLDERU_EXPORTU"`
4. Napotkane problemy: 
    - obs³uga IBExpert
    - nazewnictwo tabel, domen i procedur w Firebird
    - obs³uga metody UPDATE (pocz¹tkowo mia³em tylko CREATE zamiast CREATE OR ALTER, co skutkowa³o b³êdem)

5. Proponowane rozszerzenia 
    - obs³uga indeksów, triggerów, constraints.
    - obs³uga nadpisywania istniej¹cych plików skryptów
    - logowanie postêpu i b³êdów
    - dodanie wsparcia dla .txt i .json
