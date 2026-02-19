using System;

namespace OperatorsAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create the first Employee object and assign values to its properties.
            Employee emp1 = new Employee
            {
                Id = 101,
                FirstName = "Prabhjot",
                LastName = "Bhullar"
            };

            // Create the second Employee object and assign values to its properties.
            Employee emp2 = new Employee
            {
                Id = 101, // Same Id as emp1 to test equality by Id.
                FirstName = "John",
                LastName = "Smith"
            };

            // Compare the two Employee objects using the overloaded == operator.
            bool areEqual = (emp1 == emp2);

            // Display the comparison details and results.
            Console.WriteLine("Comparing two Employee objects by Id using overloaded operators:");
            Console.WriteLine($"Employee 1: Id={emp1.Id}, Name={emp1.FirstName} {emp1.LastName}");
            Console.WriteLine($"Employee 2: Id={emp2.Id}, Name={emp2.FirstName} {emp2.LastName}");
            Console.WriteLine();

            // Print whether the employees are considered equal (same Id).
            Console.WriteLine($"emp1 == emp2 : {areEqual}");

            // Print whether the employees are considered not equal (different Id).
            Console.WriteLine($"emp1 != emp2 : {emp1 != emp2}");

            // Pause so the console window stays open when running outside the debugger.
            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
