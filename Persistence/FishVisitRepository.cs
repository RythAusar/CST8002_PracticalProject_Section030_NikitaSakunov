/*
 * Course: CST8002_030 – Programming Language Research
 * Professor: Stanley Pieda
 * Due Date: February 22, 2026
 * Author: Nikita Sakunov
 *
 * Description:
 * Presentation layer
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
    public class FishVisitRepository
    {
        public List<FishVisitRecord> LoadFromFile(string path)
        {
            List<FishVisitRecord> records = new List<FishVisitRecord>();

            string[] lines = File.ReadAllLines(path);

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