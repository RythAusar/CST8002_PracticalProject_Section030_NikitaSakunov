/*
 * Course: CST8002_030 – Programming Language Research
 * Professor: Stanley Pieda
 * Due Date: February 1, 2026
 * Author: Nikita Sakunov
 *
 * Description:
 * Program reads csv file. Stores each record in List of FishVisitRecord and outputs them
 *
 * References:
 * [1] Microsoft, "File.ReadAllLines Method", https://learn.microsoft.com
 */

using System;
using System.Collections.Generic;
using System.IO;

namespace PracticalProject1
{
    /// <summary>
    /// Main program class.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Program's main
        /// </summary>
        static void Main()
        {
            
            Console.WriteLine("Author: Nikita Sakunov");
            Console.WriteLine("Course: CST8002");
            Console.WriteLine("Professor: Stanley Pieda");

            //Create a List of FishVisitRecord objects
            List<FishVisitRecord> records = new List<FishVisitRecord>();

            try
            {
              
                string[] lines = File.ReadAllLines("C:\\Users\\High_\\source\\repos\\PracticalProject1\\PracticalProject1\\fishData.csv");

                
                for (int i = 2; i < lines.Length && i < 10; i++)
                {
                    string[] parts = lines[i].Split(',');

                    
                    string visitDate = parts[0];
                    int siteId = int.Parse(parts[1]);
                    string species = parts[2];
                    int count = int.Parse(parts[3]);

                    
                    FishVisitRecord record = new FishVisitRecord(
                        visitDate,
                        siteId,
                        species,
                        count
                    );

                    
                    records.Add(record);
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Error: The dataset file could not be found.");
                return;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                return;
            }

            // Loop through the list and output records
            Console.WriteLine("\nFish Survey Records:\n");

            foreach (FishVisitRecord record in records)
            {
                Console.WriteLine(record);
            }

            
        }
    }
}