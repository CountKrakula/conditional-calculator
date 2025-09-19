using System;

namespace Conditional_Based_Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int result = 0;
            string operation = "";
            int firstNumber = 0;
            int secondNumber = 0;

            Console.WriteLine("Please enter number 1: ");
            string firstInput = Console.ReadLine();
            bool isNumberOne = int.TryParse(firstInput, out firstNumber);

            bool isNumberTwo = false;

            if (isNumberOne)
            {
                Console.WriteLine("Please enter number 2: ");
                string secondInput = Console.ReadLine();

                isNumberTwo = int.TryParse(secondInput, out secondNumber);
                if (isNumberTwo)
                {
                    Console.WriteLine("Please choose an arithmetic operation (Addition, Subtraction, Multiplication, Division): ");
                    operation = Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("You did not enter a number.");
                }
            }
            else
            {
                Console.WriteLine("You did not enter a number.");
            }

            if (isNumberOne && isNumberTwo)
            {
                string op = operation.Trim().ToLower();

                if (op == "addition")
                {
                    result = firstNumber + secondNumber;
                    Console.WriteLine($"{firstNumber} + {secondNumber} = {result}");
                }
                else if (op == "subtraction")
                {
                    result = firstNumber - secondNumber;
                    Console.WriteLine($"{firstNumber} - {secondNumber} = {result}");
                }
                else if (op == "multiplication")
                {
                    result = firstNumber * secondNumber;
                    Console.WriteLine($"{firstNumber} * {secondNumber} = {result}");
                }
                else if (op == "division")
                {
                    if (secondNumber == 0)
                    {
                        Console.WriteLine("Cannot divide by zero.");
                    }
                    else
                    {
                        result = firstNumber / secondNumber;
                        Console.WriteLine($"{firstNumber} / {secondNumber} = {result}");
                    }
                }
                else
                {
                    Console.WriteLine("You did not enter a valid operator.");
                }
            }
        }
    }
}
