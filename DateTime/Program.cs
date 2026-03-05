DateTime currentDate = DateTime.Now;
Console.WriteLine($"Current Date and Time: {currentDate}");


Console.WriteLine($"Year: {currentDate.Year}");
Console.WriteLine($"Month: {currentDate.Month}");
Console.WriteLine($"Day: {currentDate.Day}");
Console.WriteLine($"Hour: {currentDate.Hour}");
Console.WriteLine($"Minute: {currentDate.Minute}");
Console.WriteLine($"Second: {currentDate.Second}");
Console.WriteLine($"Millisecond: {currentDate.Millisecond}");
Console.WriteLine($"Microsecond: {currentDate.Microsecond}");
Console.WriteLine($"Nanosecond: {currentDate.Nanosecond}");

DateTime utcNow = DateTime.UtcNow;
Console.WriteLine($"UTC Time: {utcNow}");
Console.WriteLine($"Local to UTC: {currentDate.ToUniversalTime()}");
Console.WriteLine($"UTC to Local: {utcNow.ToLocalTime()}");

//Task2

int count = 0;

while (true)
{
    Console.Write("> ");
    string text = Console.ReadLine();

    if (text == "end")
    {
        break;
    }

    count++;
}

Console.WriteLine("Number of strings: " + count);




//Task3
Gauge gauge = new Gauge();

List<int> numbers = new List<int> { 1, 2, 3, 4 };
foreach (int n in numbers)
{
    gauge.Increase();
    Console.WriteLine("Value: " + gauge.value);
}

Console.WriteLine("Is Full? " + gauge.Full());
foreach (int n in numbers)
{
    gauge.Decrease();
    Console.WriteLine("Value: " + gauge.value);
}