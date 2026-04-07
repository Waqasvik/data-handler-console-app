using System;

// This class is responsible for doing a basic transformation on numbers
class DataHandler
{
    // This method receives two integers
    // It applies a math operation to the first number
    // and prints the second number without changing it
    public void TransformValues(int numberOne, int numberTwo)
    {
        // Add 100 to the first number
        int newValue = numberOne + 100;

        // Display the updated value of the first number
        Console.WriteLine("First number after adding 100: " + newValue);

        // Display the second number as received
        Console.WriteLine("Second number remains: " + numberTwo);
    }
}

// Main program class
class Program
{
    // Starting point of the application
    static void Main(string[] args)
    {
        // Create an object of DataHandler class
        DataHandler handler = new DataHandler();

        // Call method using regular arguments
        handler.TransformValues(5, 25);

        // Call method using named arguments
        handler.TransformValues(numberOne: 10, numberTwo: 50);

        // Pause console so output can be seen
        Console.ReadLine();
    }
}