using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        string filePath = "numbers.txt";

        if (!File.Exists(filePath))
        {
            Console.WriteLine($"File '{filePath}' not found!");
            return;
        }

       
        List<int> numbers = new List<int>();
        foreach (string line in File.ReadAllLines(filePath))
        {
            if (int.TryParse(line.Trim(), out int num))
            {
                numbers.Add(num);
            }
        }

        
        BigInteger[] factorials = new BigInteger[numbers.Count];

      
        Parallel.ForEach(
            numbers,
            (num, state, index) =>
            {
                factorials[index] = Factorial(num);
            }
        );

       
        for (int i = 0; i < numbers.Count; i++)
        {
            Console.WriteLine($"{numbers[i]}! = {factorials[i]}");
        }
    }

  
    static BigInteger Factorial(int n)
    {
        BigInteger result = 1;
        for (int i = 2; i <= n; i++)
            result *= i;
        return result;
    }
}
