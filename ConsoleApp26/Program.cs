using System;
using System.Numerics;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int n = int.Parse(Console.ReadLine());

       
        BigInteger result = 1;

        
        object lockObj = new object();

        Parallel.For(1, n + 1, i =>
        {
            lock (lockObj) 
            {
                result *= i;
            }
        });

        Console.WriteLine($"Factorial of {n} = {result}");
    }
}
