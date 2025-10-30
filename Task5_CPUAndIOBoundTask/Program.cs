using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5_CPUAndIOBoundTask
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // Relative paths from project root
            string projectRoot = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName;
            string filePath = Path.Combine(projectRoot, "Files", "data.txt");

            // Start both tasks concurrently
            int num = 20;
            Task<long> computeTask = Task.Run(() => CalculateFactorial(num));
            Task<string> readTask = ReadFileAsync(filePath);

            Console.WriteLine("Running CPU-bound and IO-bound tasks together...");

            await Task.WhenAll(computeTask, readTask);

            // Retrieve results
            long factorialResult = computeTask.Result;
            string fileContent = readTask.Result;

            Console.WriteLine($"Factorial of {num}: {factorialResult}");
            Console.WriteLine($"File content:\n{fileContent}");
        }

        static long CalculateFactorial(int n)
        {
            long result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }

        static async Task<string> ReadFileAsync(string path)
        {
            using (var reader = new StreamReader(path, Encoding.UTF8))
            {
                return await reader.ReadToEndAsync();
            }
        }
    }


}
