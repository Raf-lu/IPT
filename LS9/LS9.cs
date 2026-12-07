
Console.WriteLine("Welcome to Mensa");

Console.Write("Article name: ");
string artikelname = Console.ReadLine();

Console.Write("Price of one in CHF: ");
decimal einzelpreis = Convert.ToDecimal(Console.ReadLine());

// Menge wiederholt abfragen
int menge;

do
{
    Console.Write("Quantity: ");
    menge = Convert.ToInt32(Console.ReadLine());

    if (menge < 1)
    {
        Console.WriteLine("Invalid quantity. Please enter a quantity of at least 1.");
    }

} while (menge < 1);

// Rabatt berechnen
decimal rabatt = 0;

if (menge <= 2)
{
    rabatt = 0;
}
else if (menge <= 4)
{
    rabatt = 0.10m;
}
else
{
    rabatt = 0.20m;
}

// Preise berechnen
decimal gesamtpreis = einzelpreis * menge;
decimal rabattbetrag = gesamtpreis * rabatt;
decimal endpreis = gesamtpreis - rabattbetrag;

// Beleg ausgeben
Console.WriteLine("------------------------");
Console.WriteLine("Receipt");
Console.WriteLine("Article: " + artikelname);
Console.WriteLine("Price per item: CHF " + einzelpreis.ToString("F2"));
Console.WriteLine("Quantity: " + menge);
Console.WriteLine("Total price: CHF " + gesamtpreis.ToString("F2"));
Console.WriteLine("Discount: CHF " + rabattbetrag.ToString("F2"));
Console.WriteLine("Final price: CHF " + endpreis.ToString("F2"));

Console.WriteLine("------------------------");

// Etiketten für jede Einheit erstellen
Console.WriteLine("Labels:");

for (int i = 1; i <= menge; i++)
{
    Console.WriteLine("Label number " + i + ": " + artikelname);
}
