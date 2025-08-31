using System;
using System.Numerics;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int n = int.Parse(Console.ReadLine());

        
        BigInteger factorial = 1;
        object lockObj = new object();

        Parallel.For(1, n + 1, i =>
        {
            lock (lockObj)
            {
                factorial *= i;
            }
        });

        Console.WriteLine($"Factorial of {n} = {factorial}");

        
        int digitCount = 0;
        int digitSum = 0;

        Parallel.Invoke(
            () =>
            {
              
                digitCount = factorial.ToString().Length;
            },
            () =>
            {
                
                string numStr = factorial.ToString();
                int sum = 0;
                foreach (char c in numStr)
                {
                    sum += c - '0';
                }
                digitSum = sum;
            }
        );

        
        Console.WriteLine($"Number of digits in {n}! = {digitCount}");
        Console.WriteLine($"Sum of digits in {n}! = {digitSum}");
    }
}
