using System;

namespace ArchiveApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Archive Class Demonstration");
            Console.WriteLine("===========================\n");

            DemonstrateNormalCase();
            DemonstrateHighCompression();
            DemonstrateErrorCases();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static void DemonstrateNormalCase()
        {
            Console.WriteLine("1. Normal Case:");
            Archive archive = new Archive(100.0);
            Console.WriteLine($"Original file size: {archive.FileSizeMB} MB");
            Console.WriteLine($"Size in KB: {archive.ConvertToKB():F2} KB");

            double ratio = 2.5;
            Console.WriteLine($"Compression ratio: {ratio}");
            Console.WriteLine($"Compressed size: {archive.CalculateCompressedSize(ratio):F2} MB");
            Console.WriteLine($"Percentage of original: {archive.CalculateCompressionPercentage(ratio):F2}%\n");
        }

        static void DemonstrateHighCompression()
        {
            Console.WriteLine("2. High Compression Case:");
            Archive archive = new Archive(500.0);
            Console.WriteLine($"Original file size: {archive.FileSizeMB} MB");

            double ratio = 10.0;
            Console.WriteLine($"Compression ratio: {ratio}");
            Console.WriteLine($"Compressed size: {archive.CalculateCompressedSize(ratio):F2} MB");
            Console.WriteLine($"Percentage of original: {archive.CalculateCompressionPercentage(ratio):F2}%\n");
        }

        static void DemonstrateErrorCases()
        {
            Console.WriteLine("3. Error Case Demonstration:");

            try
            {
                Archive archive = new Archive(-100.0);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error creating archive with negative size: {ex.Message}");
            }

            try
            {
                Archive archive = new Archive(100.0);
                archive.CalculateCompressedSize(0.0);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error with zero compression ratio: {ex.Message}");
            }
        }
    }
}