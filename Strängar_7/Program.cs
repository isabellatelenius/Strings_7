// ==============================
// STRINGS
// ==============================

// Strings går att indexera.
// De kan ses ungefär som en read-only sekvens av char.
//
// Det betyder att vi kan läsa enskilda tecken med hjälp av index,
// men vi kan inte ändra tecknen direkt.

var text = "Hello world!";


// ==============================
// STRING LENGTH
// ==============================

// .Length ger antalet tecken i strängen som ett heltal.

Console.WriteLine(text.Length);


// ==============================
// STRING INDEXING
// ==============================

// Index börjar på 0.
//
// text[0] = första tecknet
// text[1] = andra tecknet
// text[2] = tredje tecknet

Console.WriteLine(text[2]);

// Detta fungerar inte:
//
// text[2] = 'A';
//
// Strings är immutable (oföränderliga),
// vilket betyder att enskilda tecken inte kan ändras direkt.


// ==============================
// LOOP THROUGH A STRING WITH FOR
// ==============================

// Med en for-loop kan vi gå igenom strängen
// tecken för tecken med hjälp av index.

Console.WriteLine("\nLoopa igenom bokstav för bokstav med hjälp av index:");

for (int i = 0; i < text.Length; i++)
{
    Console.Write(text[i]);

    if (i < 4)
    {
        Console.Write("-");
    }
}


// ==============================
// LOOP THROUGH A STRING WITH FOREACH
// ==============================

// Med foreach kan vi gå igenom varje char
// i strängen utan att använda index.

Console.WriteLine("\n\nLoopa igenom bokstav för bokstav med foreach:");

foreach (char character in text)
{
    Console.WriteLine(character);
}


// ==============================
// CHAR AND EMPTY STRING
// ==============================

// En char innehåller ett enda tecken
// och skrivs med single quotes.

char myChar = '\'';

// string.Empty representerar en tom sträng.

string myString = string.Empty;


// ==============================
// STANDARD STRING LITERAL
// ==============================

// En vanlig string literal börjar och slutar med double quotes.
//
// Escape sequences används för att skriva vissa specialtecken.

Console.WriteLine("\nDetta är \"en\" te\txt! \\n");


// ==============================
// ESCAPE SEQUENCES
// ==============================

// Escape sequences börjar med backslash (\).
//
// \n   = new line
// \t   = tab
// \'   = single quote
// \"   = double quote
// \\   = backslash

Console.WriteLine();


// ==============================
// INTERPOLATED STRING
// ==============================

// En interpolated string börjar med $ före "".
//
// Med { } kan man lägga in variabler och uttryck direkt i texten.

Console.WriteLine(
    $"Detta är en {3 + 5} interpolation-string. Här är en single quote: {myChar}"
);

Console.WriteLine();


// ==============================
// VERBATIM STRING
// ==============================

// En verbatim string börjar med @ före "".
//
// Backslashes behöver inte escape:as på samma sätt.
// För att skriva ett " inuti strängen använder man två "".

Console.WriteLine(@"C:\Users\""Fredrik Johansson""\Download");

Console.WriteLine();


// ==============================
// RAW STRING LITERAL
// ==============================

// En raw string literal börjar och slutar med minst tre double quotes.
//
// Den är användbar när man vill skriva text
// med många citationstecken eller flera rader
// utan att använda escape sequences.

Console.WriteLine("""
for (int i = 0; i < text.Length; i++)
{
    Console.Write(text[i]);

    if (i < 4)
    {
        Console.Write("-");
    }
}
""");