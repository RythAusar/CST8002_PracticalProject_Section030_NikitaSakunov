/*
 * Course: CST8002_030 – Programming Language Research
 * Professor: Stanley Pieda
 * Due Date: March 2026
 * Author: Nikita Sakunov
 *
 * Description:
 * Presentation layer of the application. Provides a console-based
 * user interface for interacting with fish visit records.
 *
 * PP03 Addition:
 * Menu option 7 allows the user to sort the in-memory collection
 * by a chosen column (Visit Date, Site ID, Species, or Count)
 * in ascending or descending order.
 *
 * References:
 * [1] Microsoft, "File.ReadAllLines Method", https://learn.microsoft.com
 * [2] Microsoft, "Enumerable.OrderBy Method", https://learn.microsoft.com
 */

using System;
using PracticalProject1.Business;
using PracticalProject1.Model;

namespace PracticalProject1
{
    /// <summary>
    /// Entry point of the application.
    ///
    /// Handles all user interaction and menu navigation.
    /// Communicates with the Business Layer to perform
    /// CRUD operations, file persistence, and sorting.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Main method of the application.
        ///
        /// Displays the menu system and processes user input
        /// to perform actions such as loading, displaying,
        /// adding, editing, deleting, saving, and sorting records.
        /// </summary>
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
                Console.WriteLine("7. Sort Records");
                Console.WriteLine("0. Exit");

                Console.Write("Choose option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        /// <summary>
                        /// Displays all records stored in memory.
                        /// </summary>
                        var records = service.GetAll();
                        for (int i = 0; i < records.Count; i++)
                            Console.WriteLine($"{i}: {records[i]}");
                        break;

                    case "2":
                        /// <summary>
                        /// Creates a new record from user input
                        /// and adds it to memory.
                        /// </summary>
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
                        /// <summary>
                        /// Edits an existing record's Count value.
                        /// </summary>
                        Console.Write("Index to edit: ");
                        int editIndex = int.Parse(Console.ReadLine());

                        Console.Write("New Count: ");
                        int newCount = int.Parse(Console.ReadLine());

                        var record = service.Get(editIndex);
                        record.Count = newCount;
                        service.Update(editIndex, record);
                        break;

                    case "4":
                        /// <summary>
                        /// Deletes a record from memory using index.
                        /// </summary>
                        Console.Write("Index to delete: ");
                        int deleteIndex = int.Parse(Console.ReadLine());
                        service.Delete(deleteIndex);
                        break;

                    case "5":
                        /// <summary>
                        /// Reloads dataset from disk, replacing in-memory data.
                        /// </summary>
                        service.Load(path);
                        break;

                    case "6":
                        /// <summary>
                        /// Saves in-memory records to disk using a GUID filename.
                        /// </summary>
                        service.Save();
                        break;

                    case "7":
                        /// <summary>
                        /// Prompts the user to choose a sort column and direction,
                        /// then sorts the in-memory list using LINQ OrderBy.
                        /// </summary>
                        Console.WriteLine("\n--- SORT RECORDS ---");
                        Console.WriteLine("Sort by:");
                        Console.WriteLine("1. Visit Date");
                        Console.WriteLine("2. Site ID");
                        Console.WriteLine("3. Species");
                        Console.WriteLine("4. Count");
                        Console.Write("Choose column: ");
                        string colChoice = Console.ReadLine();

                        string column = colChoice switch
                        {
                            "1" => "visitdate",
                            "2" => "siteid",
                            "3" => "species",
                            "4" => "count",
                            _   => "visitdate"
                        };

                        Console.WriteLine("Direction:");
                        Console.WriteLine("1. Ascending");
                        Console.WriteLine("2. Descending");
                        Console.Write("Choose direction: ");
                        string dirChoice = Console.ReadLine();
                        bool descending = dirChoice == "2";

                        service.Sort(column, descending);
                        Console.WriteLine($"Records sorted by {column} ({(descending ? "descending" : "ascending")}).");
                        break;

                    case "0":
                        /// <summary>
                        /// Terminates the application loop.
                        /// </summary>
                        running = false;
                        break;
                }
            }
        }
    }
}
