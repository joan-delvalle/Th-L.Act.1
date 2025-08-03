using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Th_L.Act._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] ages = new int[5];
                int teenagerCount = 0;

                Console.WriteLine("=== Customer Age Survey ===");

                for (int i = 0; i < ages.Length; i++)
                {
                    int age;
                    while (true)
                    {
                        Console.Write($"Enter age of customer #{i + 1} (10–99): ");
                        if (int.TryParse(Console.ReadLine(), out age))
                        {
                            if (age >= 10 && age <= 99)
                            {
                                ages[i] = age;
                                if (age >= 13 && age <= 19)
                                {
                                    teenagerCount++;
                                }
                                break; 
                            }
                            else
                            {
                                Console.WriteLine("❌ Invalid age. Must be between 10 and 99.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("❌ Invalid input. Please enter a numeric value.");
                        }
                    }
                }

                Console.WriteLine("\n✅ Valid Ages Collected:");
                foreach (int age in ages)
                {
                    Console.WriteLine($"- {age}");
                }

                Console.WriteLine($"\n👦 Number of teenagers (13–19): {teenagerCount}");
            
        }

    }
}

