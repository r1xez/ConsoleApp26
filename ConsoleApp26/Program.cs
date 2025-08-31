using System;
using System.Linq;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        int[] array = { 5, 3, 7, 3, 9, 1, 5, 7, 2, 8, 1 };

        Console.WriteLine("Original array: " + string.Join(", ", array));

       
        Task<int[]> task1 = Task.Run(() =>
        {
            int[] unique = array.Distinct().ToArray();
            Console.WriteLine("After removing duplicates: " + string.Join(", ", unique));
            return unique;
        });

       
        Task<int[]> task2 = task1.ContinueWith(prevTask =>
        {
            int[] sorted = prevTask.Result.OrderBy(x => x).ToArray();
            Console.WriteLine("After sorting: " + string.Join(", ", sorted));
            return sorted;
        });

        
        Task task3 = task2.ContinueWith(prevTask =>
        {
            int[] sortedArray = prevTask.Result;
            Console.Write("Enter number to search: ");
            int target = int.Parse(Console.ReadLine());

            int index = Array.BinarySearch(sortedArray, target);

            if (index >= 0)
                Console.WriteLine($"Number {target} found at index {index}.");
            else
                Console.WriteLine($"Number {target} not found.");
        });

        task3.Wait(); 
    }
}
