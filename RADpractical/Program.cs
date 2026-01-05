using System;

try
{
    int[] numbers = { 1, 2, 3};
    Console.WriteLine(numbers[5]);
}
catch (IndexOutOfRangeException)
{
    Console.WriteLine("Error: Index is out of range!");
}
