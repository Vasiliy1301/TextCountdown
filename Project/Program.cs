namespace TextCountdown;

public class Program
{
Console.Write("\n=== Create a report for today ===\n");

Console.Write("\nEnter title: ");
string title = Console.ReadLine();

Console.Write("\nEnter date (day/month): ");
string date = Console.ReadLine();

Console.Write("\nEnter the number of events: ");
int numberEvents = Convert.ToInt32(Console.ReadLine());

StringBuilder reportBuilder = new();

for (int i = 0; i < numberEvents; i++)
{
    Console.Write($"\nEnter event #{i}: ");
    reportBuilder.Append(Console.ReadLine());
    
    Console.Write("\nEnter event quantity: ");
    reportBuilder.AppendLine($" - {Console.ReadLine()}");
}

Console.Clear();

Console.WriteLine($"\n=== General Report ===\nTitle: {title}\nDate: {date}/2025\nNumber of events: {numberEvents}\n" +
                  $"Events: {reportBuilder}{new string('=', 22)}");
}