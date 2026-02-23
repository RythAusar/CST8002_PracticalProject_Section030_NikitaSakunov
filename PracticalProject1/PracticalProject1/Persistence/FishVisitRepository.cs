/*
 * Course: CST8002_030 – Programming Language Research
 * Professor: Stanley Pieda
 * Due Date: February 22, 2026
 * Author: Nikita Sakunov
 *
 * Description:
 * Persistence Layer of the application.
 * Responsible for reading from and writing to CSV files.
 *
 * References:
 * [1] Microsoft, "C# Classes", https://learn.microsoft.com
*/

using System;
using System.Collections.Generic;
using System.IO;
using PracticalProject1.Model;

namespace PracticalProject1.Persistence
{
    /// <summary>
    /// Handles file input and output operations for FishVisitRecord data.
    /// 
    /// Responsible for loading records from a CSV dataset
    /// and saving in-memory records to a new CSV file.
    /// </summary>
    public class FishVisitRepository
    {
        /// <summary>
        /// Loads fish visit records from a CSV file.
        /// Reads up to the first 100 records (excluding header rows if present).
        /// </summary>
        /// <param name="path">The file path of the CSV dataset.</param>
        /// <returns>
        /// A list of FishVisitRecord objects populated from the file.
        /// </returns>
        /// <exception cref="IOException">
        /// Thrown if the file cannot be accessed.
        /// </exception>
        public List<FishVisitRecord> LoadFromFile(string path)
        {
            List<FishVisitRecord> records = new List<FishVisitRecord>();

            string[] lines = File.ReadAllLines(path);

            // Start from line index 2 assuming first two lines are headers
            for (int i = 2; i < lines.Length && i <= 100; i++)
            {
                string[] parts = lines[i].Split(',');

                records.Add(new FishVisitRecord(
                    parts[0],
                    int.Parse(parts[1]),
                    parts[2],
                    int.Parse(parts[3])
                ));
            }

            return records;
        }

        /// <summary>
        /// Saves the in-memory fish visit records to a new CSV file.
        /// The filename is generated using a GUID to ensure uniqueness.
        /// </summary>
        /// <param name="records">
        /// The list of FishVisitRecord objects to persist to disk.
        /// </param>
        public void SaveToFile(List<FishVisitRecord> records)
        {
            string fileName = $"FishData_{Guid.NewGuid()}.csv";

            using (StreamWriter writer = new StreamWriter(fileName))
            {
                writer.WriteLine("VisitDate,SiteId,Species,Count");

                foreach (var record in records)
                {
                    writer.WriteLine(record.ToCsv());
                }
            }
        }
    }
}