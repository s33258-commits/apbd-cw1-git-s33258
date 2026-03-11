try
{
    Console.Write("Enter a number: ");
    string input = Console.ReadLine();
    double number = double.Parse(input);

    Console.WriteLine($"Square: {StatisticsHelper.Square(number)}");
    Console.WriteLine($"Average of {number} and 10 is: {StatisticsHelper.Average(number, 10)}");
}
catch (FormatException)
{
    Console.WriteLine("Error: You must enter a valid number.");
}
