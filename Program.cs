try
{
    Console.Write("Enter a number: ");
    string input = Console.ReadLine();
    double number = double.Parse(input);

    Console.WriteLine($"Square: {StatisticsHelper.Square(number)}");
}
catch (FormatException)
{
    Console.WriteLine("Error: You must enter a valid number.");
}
