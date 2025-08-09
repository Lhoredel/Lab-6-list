using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_6_list
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> cities = new List<string>();
            Console.WriteLine("Enter city names (type 'exit' to finish):");

            while (true)
            {
                string input = Console.ReadLine();
                if (input.ToLower() == "exit") 
                    break;
                cities.Add(input);
            }

            var sortedCities = cities.Distinct().OrderBy(c => c);
            Console.WriteLine("\nSorted Cities:");
            foreach (string city in sortedCities) 
            Console.WriteLine(city);
        }
    }
    }

