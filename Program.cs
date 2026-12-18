Console.WriteLine("Enter Name:-");
string name = Console.ReadLine();

Console.Write("Enter your birth year: ");
int.TryParse(Console.ReadLine(), out int birthyear);

Console.WriteLine($"Hi {name}, you are roughly {2026 - birthyear} years old.");