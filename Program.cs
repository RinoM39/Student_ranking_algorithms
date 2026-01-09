using System;

namespace Project_Algorithms
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RecordRegistry registry = new RecordRegistry();
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"\n--- Entry Form ({i + 1}/5) ---");
                Console.Write("Set ID: "); int id = int.Parse(Console.ReadLine());
                Console.Write("Enter Full Name: "); string name = Console.ReadLine();
                Console.Write("Enter Residence: "); string city = Console.ReadLine();
                Console.Write("Score 1: "); double m1 = double.Parse(Console.ReadLine());
                Console.Write("Score 2: "); double m2 = double.Parse(Console.ReadLine());
                Console.WriteLine("Position? (1: Start, 2: End): ");
                int pos = int.Parse(Console.ReadLine());
                if (pos == 1) registry.PrependEntry(id, name, city, m1, m2);
                else registry.AppendEntry(id, name, city, m1, m2);
            }

            Console.WriteLine("\n--- Current Records ---");
            registry.DisplayAll();
            Console.WriteLine("\nSort By: 1) Name  2) Mean Score");
            if (int.Parse(Console.ReadLine()) == 1) registry.SortByTitle();
            else registry.SortByMean();

            registry.DisplayAll();
            Console.Write("\nSearch for specific mean: ");
            registry.FilterByMean(double.Parse(Console.ReadLine()));
            Console.WriteLine("\nDone. Press Enter.");
            Console.ReadLine();
        }
    }
}