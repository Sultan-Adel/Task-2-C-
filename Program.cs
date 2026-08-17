using System;

namespace ConsoleApp13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Problem-1
            /* 
            Multi-line comment:
            This program adds two numbers together 
            (10 and 20) and prints the result.
            */

            // Create the first variable and set it to 10
            int x = 10;

            // Create the second variable and set it to 20
            int y = 20;

            // Add x and y, then save the result in sum
            int sum = x + y;

            // Print the final sum to the screen
            Console.WriteLine("Problem-1 : ");
            Console.WriteLine(sum);
            Console.WriteLine("--------------------");
            #endregion

            #region Problem-2
            /* 
            Part 1: Identify and fix the errors in the code snippet.
            Fixed code with proper types, declared variables, and correct capitalization:
            */
            Console.WriteLine("Problem-2 :");
            int a = 10;
            int b = 20;
            Console.WriteLine(a + b);

            //Part 2: Difference between Runtime Error and Logical Error with examples.
            /*
            //1. Runtime Error:
            a = 10;
            b = 0;
            int result = a / b; // Crashes the program
            Console.WriteLine(result);
            */

            //2. Logical Error:
            a = 10;
            b = 5;
            int total = a - b; // Gives 5 instead of 15
            Console.WriteLine(total);
            Console.WriteLine("--------------------");
            #endregion

            #region Problem-3
            string fullName = "Sultan Adel";
            int age = 21;
            int monthlySalary = 20000;
            bool isStudent = false;
            Console.WriteLine("Problem-3");
            Console.WriteLine($"Name: {fullName}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Monthly Salary: {monthlySalary}");
            Console.WriteLine($"Is Student: {isStudent}");
            Console.WriteLine("--------------------");
            #endregion

            #region Problem-4
            Person p1 = new Person();
            p1.Name = "Sultan";

            Person p2 = p1;

            p2.Name = "Adel";
            Console.WriteLine("Problem-4");
            Console.WriteLine(p1.Name);
            Console.WriteLine("--------------------");
            #endregion

            #region Problem-5
            //Part 1: Program calculating Sum, Difference, Product, Division, and Remainder for x = 15 and y = 4.

            int num1 = 15;
            int num2 = 4;

            int sum1 = num1 + num2;
            int difference = num1 - num2;
            int product = num1 * num2;
            double division = (double)num1 / num2;
            int remainder = num1 % num2;
            Console.WriteLine("Problem-5");
            Console.WriteLine($"Sum: {sum1}");
            Console.WriteLine($"Difference: {difference}");
            Console.WriteLine($"Product: {product}");
            Console.WriteLine($"Division: {division}");
            Console.WriteLine($"Remainder: {remainder}");

            //  Part 2: What will be the output of the code snippet? Explain why.
            int q = 2;
            int w = 7;
            Console.WriteLine(q % w);
            Console.WriteLine("--------------------");

            #endregion

            #region Problem-6
            int number = 14;
            Console.WriteLine("Problem-6");
            if (number > 10 && number % 2 == 0)
            {
                Console.WriteLine("The number is greater than 10 and even.");
            }
            else
            {
                Console.WriteLine("The number does not meet both conditions.");
            }
            Console.WriteLine("--------------------");
            #endregion

            #region Problem-7
            double userDouble = 15.75;

            int explicitInt = (int)userDouble;

            int regularInt = 10;
            double implicitDouble = regularInt;
            Console.WriteLine("Problem-7");
            Console.WriteLine($"Original Double: {userDouble}");
            Console.WriteLine($"Explicit Cast (double to int): {explicitInt}");
            Console.WriteLine($"Implicit Cast (int to double): {implicitDouble}");
            Console.WriteLine("--------------------");
            #endregion

            #region Problem-8
            Console.WriteLine("Problem-8");
            Console.Write("Enter your age: ");
            string ageString = Console.ReadLine();

            try
            {
                int age01 = int.Parse(ageString);

                if (age01 > 0)
                {
                    Console.WriteLine($"Valid age entered: {age01}");
                }
                else
                {
                    Console.WriteLine("Invalid age: Age must be greater than 0.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: The input is not a valid number (e.g., letters were entered).");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Error: The number entered is too large or too small for an integer.");
            }
            Console.WriteLine("--------------------");
            #endregion

            #region Problem-9
            Console.WriteLine("Problem-9");
            int s = 5;
            // Prefix: Increments 's' first, then uses the new value
            Console.WriteLine($"Prefix (++s): {++s}"); // Output: 6

            int ss = 5;
            // Postfix: Uses the current value of 'ss' first, then increments 'ss' afterwards
            Console.WriteLine($"Postfix (ss++): {ss++}"); // Output: 5
            Console.WriteLine($"Value of ss after postfix: {ss}"); // Output: 6
            Console.WriteLine("--------------------");
            #endregion
        }
    }
}
