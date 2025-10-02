// See https://aka.ms/new-console-template for more information

using System;
//1 завдання
namespace Tasks
{
    class EvenNumbers
    {
        static void Main()
        {
            Console.WriteLine();
            for (int i = 0; i <= 21; i = i + 2)
            {
                Console.WriteLine(i);
            }
            SumNumbers.Run();
            MultiplicationTable.Run();
            FactorialCalculator.Run();
            PrimeNumbers.Run();
            BinaryConverter.Run();
            FibonacciSequence.Run();
            GCDCalculator.Run();
        }

    }

    //2 завдання
    class SumNumbers
    {
        public static void Run()
        {
            Console.WriteLine();
            int sum = 0;
            for (int i = 1; i <= 100; i++)
            {
                sum += i;

            }
            Console.WriteLine($"Sum of numbers from 1 to 100 is: {sum}");
        }
    }


    //3 завдання
    class MultiplicationTable
    {
        public static void Run()
        {
            Console.WriteLine();
            Console.Write("Enter a number for multiplication table:");
            if (int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("Multiplication table for number {number}:");

                for (int i = 1; i <= 10; i++)
                {

                    Console.WriteLine($"{number}*{i} = {number * i}");
                }
            }
            else
            {
                Console.WriteLine("Invalid number entered.");

            }
        }
    }


    //4 завдання
    class FactorialCalculator
    {
        public static void Run()
        {
            Console.WriteLine();
            Console.Write("Enter a number: ");
            if (int.TryParse(Console.ReadLine(), out int n) && n >= 0)
            {
                long factorial = 1;
                for (int i = 2; i <= n; i++)
                {
                    factorial *= i;
                }
                Console.WriteLine($"Factorial {n}: {factorial}");
            }
            else
            {
                Console.WriteLine("Invalid number entered.");
            }
        }
    }

        //5 завдання
        
        class PrimeNumbers
        {
            public static void Run()
            {
                int sum = 0;
                for (int i = 2; i <= 50; i++)
                {
                    if (IsPrime(i))
                    {
                        sum += i;
                    }
                }
                Console.WriteLine($"Sum numbers: {sum}");
            }

            static bool IsPrime(int number)
            {
                if (number < 2) return false;
                for (int i = 2; i <= Math.Sqrt(number); i++)
                {
                    if (number % i == 0)
                        return false;
                }
                return true;
            }
        }
    }

//6 завдання
class BinaryConverter
{
    public static void Run()
    {
        Console.WriteLine();
        Console.Write("Enter a number: ");
        if (int.TryParse(Console.ReadLine(), out int number))
        {
            string binary = Convert.ToString(number, 2);
            Console.WriteLine($"Binary number {number}: {binary}");
        }
        else
        {
            Console.WriteLine("Invalid number entered.");
        }
    }
}

// 7 завдання
class FibonacciSequence
{
    public static void Run()
    {
        Console.WriteLine();
        Console.Write("Enter the limit for the Fibonacci number: ");
        if (int.TryParse(Console.ReadLine(), out int limit) && limit > 0)
        {
            int a = 0, b = 1, sum = 0, count = 0;
            Console.Write("Fibonacci numbers smaller tnan {0}: ", limit);
            while (a < limit)
            {
                Console.Write(a + " ");
                sum += a;
                count++;
                int temp = a;
                a = b;
                b = temp + b;
            }
            Console.WriteLine();
            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"The number of elements: {count}");
        }
        else
        {
            Console.WriteLine("Invalid number entered.");
        }
    }
}
// 8 завдання
class GCDCalculator
{
    public static void Run()
    {
        Console.WriteLine();
        Console.Write("Enter the first number: ");
        if (int.TryParse(Console.ReadLine(), out int a) && a > 0)
        {
            Console.Write("Enter the second number: ");
            if (int.TryParse(Console.ReadLine(), out int b) && b > 0)
            {
                int gcd = GCD(a, b);
                Console.WriteLine($"GCD number {a} і {b}: {gcd}");
            }
            else
            {
                Console.WriteLine("Invalid the second number.");
            }
        }
        else
        {
            Console.WriteLine("Invalid the first number.");
        }
    }

    static int GCD(int x, int y)
    {
        while (y != 0)
        {
            int temp = y;
            y = x % y;
            x = temp;
        }
        return x;
    }
}