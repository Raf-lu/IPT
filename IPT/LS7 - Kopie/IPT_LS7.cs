// A3
for (int x = 0; x <= 14; x+=2)
{
    Console.WriteLine(x);
}
// A4
Console.WriteLine("--------------------------------------------------------------------");
int akku = 3;
while (akku > 0)
{
    Console.WriteLine("Noch " + akku + " Einheit");
    akku--;
}
// A5
Console.WriteLine("--------------------------------------------------------------------");
int s = 5;
while (s > 0)
{
    Console.WriteLine(s);
    s--;
}
Console.WriteLine("Start!");
// A6
Console.WriteLine("--------------------------------------------------------------------");
int tickets = 1; 
while (tickets <= 4)
{
    Console.WriteLine("Ticket " + tickets);
    tickets++;
}
// A7 // A9
Console.WriteLine("--------------------------------------------------------------------");
int auswahl;
do
{
    Console.WriteLine("Choose 1 or 2 or 3: ");
    auswahl = Convert.ToInt32(Console.ReadLine());
} while (auswahl != 1 && auswahl != 2 && auswahl != 3);
Console.WriteLine("thx");
