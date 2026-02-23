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
using PracticalProject1.Business;
using PracticalProject1.Model;

namespace PracticalProject1
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Program by Nikita Sakunov");

            FishVisitService service = new FishVisitService();
            string path = "C:\\Users\\High_\\source\\repos\\PracticalProject1\\PracticalProject1\\fishData.csv";

            try
            {
                service.Load(path);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading file: {ex.Message}");
            }

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n--- MENU ---");
                Console.WriteLine("1. Display Records");
                Console.WriteLine("2. Add Record");
                Console.WriteLine("3. Edit Record");
                Console.WriteLine("4. Delete Record");
                Console.WriteLine("5. Reload Data");
                Console.WriteLine("6. Save Data");
                Console.WriteLine("0. Exit");

                Console.Write("Choose option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var records = service.GetAll();
                        for (int i = 0; i < records.Count; i++)
                            Console.WriteLine($"{i}: {records[i]}");
                        break;

                    case "2":
                        Console.Write("Date: ");
                        string date = Console.ReadLine();

                        Console.Write("Site ID: ");
                        int site = int.Parse(Console.ReadLine());

                        Console.Write("Species: ");
                        string species = Console.ReadLine();

                        Console.Write("Count: ");
                        int count = int.Parse(Console.ReadLine());

                        service.Add(new FishVisitRecord(date, site, species, count));
                        break;

                    case "3":
                        Console.Write("Index to edit: ");
                        int editIndex = int.Parse(Console.ReadLine());

                        Console.Write("New Count: ");
                        int newCount = int.Parse(Console.ReadLine());

                        var record = service.Get(editIndex);
                        record.Count = newCount;
                        service.Update(editIndex, record);
                        break;

                    case "4":
                        Console.Write("Index to delete: ");
                        int deleteIndex = int.Parse(Console.ReadLine());
                        service.Delete(deleteIndex);
                        break;

                    case "5":
                        service.Load(path);
                        break;

                    case "6":
                        service.Save();
                        break;

                    case "0":
                        running = false;
                        break;
                }
            }
        }
    }
}