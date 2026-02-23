/*
 * Course: CST8002_030 – Programming Language Research
 * Professor: Stanley Pieda
 * Due Date: February 22, 2026
 * Author: Nikita Sakunov
 *
 * Description:
 * A DTO file describing species of the fish and visit date
 *
 * References:
 * [1] Microsoft, "C# Classes", https://learn.microsoft.com
*/

using System;

namespace PracticalProject1.Model
{
    public class FishVisitRecord
    {
        public string VisitDate { get; set; }
        public int SiteId { get; set; }
        public string Species { get; set; }
        public int Count { get; set; }

        public FishVisitRecord(string visitDate, int siteId, string species, int count)
        {
            VisitDate = visitDate;
            SiteId = siteId;
            Species = species;
            Count = count;
        }

        public override string ToString()
        {
            return $"{VisitDate} | Site {SiteId} | {Species} | Count: {Count}";
        }

        public string ToCsv()
        {
            return $"{VisitDate},{SiteId},{Species},{Count}";
        }
    }
}