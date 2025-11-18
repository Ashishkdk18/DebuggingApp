using System;

class Program
{
    static void Main()
    {
        // Step 1: Ask user for input
        Console.Write("Enter marks obtained: ");
        string marksInput = Console.ReadLine();

        Console.Write("Enter total marks: ");
        string totalInput = Console.ReadLine();

        // Step 2: TryParse to convert string to integer
        bool isMarksValid = int.TryParse(marksInput, out int marks);
        bool isTotalValid = int.TryParse(totalInput, out int total);

        if (!isMarksValid || !isTotalValid)
        {
            Console.WriteLine("Invalid input! Please enter valid integers.");
            return;
        }

        // Breakpoint 1: Before calculation
        Console.WriteLine("Debug: Before calculation -> marks = {0}, total = {1}", marks, total);

        // Step 3: Calculate percentage
        double percentage = marks / total * 100;

        // Breakpoint 2: After calculation
        Console.WriteLine("Debug: After calculation -> percentage = {0}", percentage);

        // Step 4: Print percentage
        Console.WriteLine("Percentage: " + percentage + "%");
    }
}
