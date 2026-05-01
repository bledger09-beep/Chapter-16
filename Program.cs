using System;
using System.Collections.Generic;

namespace ReverseNumbersStack
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<int> numbers = new Stack<int>();

            Console.Write("Enter how many numbers: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Enter number {i + 1}: ");
                int number = int.Parse(Console.ReadLine());

                numbers.Push(number);
            }

            Console.WriteLine("Numbers in reversed order:");

            while (numbers.Count > 0)
            {
                Console.WriteLine(numbers.Pop());
            }
        }
    }
}