using System;
using System.IO;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Console.Write("Enter start of range: ");
        int start = int.Parse(Console.ReadLine());

        Console.Write("Enter end of range: ");
        int end = int.Parse(Console.ReadLine());

        string filePath = "multiplication_table.txt";

       
        object lockObj = new object();

        using (StreamWriter writer = new StreamWriter(filePath, false))
        {
            Parallel.For(start, end + 1, i =>
            {
                string[] lines = new string[10];

                for (int j = 1; j <= 10; j++)
                {
                    lines[j - 1] = $"{i} * {j} = {i * j}";
                }

                lock (lockObj) 
                {
                    foreach (string line in lines)
                        writer.WriteLine(line);
                }
            });
        }

        Console.WriteLine($"Multiplication table for range {start} to {end} has been saved to {filePath}");
    }
}
