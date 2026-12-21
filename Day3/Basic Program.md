int attendence = 78;

if (attendence >= 75)
{
    Console.WriteLine("ELIGIBLE for exam");
}
else
{
    Console.WriteLine("Attendence Shortage");
}

string status = (attendence >= 75) ? "pass" : "detained";

Console.WriteLine("Status: " + status);

var name = "Prince";
Console.WriteLine($"Hello {name}");

for (int i = 1; i <= 3; i++)
{
    Console.WriteLine($"Attempt {i}");
}

var battery = 10;

while (battery > 0)
{
    Console.WriteLine($"Your battery percentage is {battery}");
    battery--;
}

string[] squads = { "Quantum", "Start Stack", "Binary Marvels", "Vibranium Core" };

foreach (var squad in squads)
{
    Console.WriteLine(squad);
}

Console.WriteLine("Enter your name:");
string? userName = Console.ReadLine();

Console.Write("Enter your birth year: ");
int.TryParse(Console.ReadLine(), out int birthYear);

Console.WriteLine($"Hi {userName}, you are roughly {2026 - birthYear} years old.");