/*
 * Course: CST8002_030 – Programming Language Research
 * Professor: Stanley Pieda
 * Due Date: February 1, 2026
 * Author: Nikita Sakunov
 *
 * Description:
 * A DTO file describing species of the fish and visit date
 *
 * References:
 * [1] Microsoft, "C# Classes", https://learn.microsoft.com
*/

using System;

namespace PracticalProject1
{
    /// <summary>
    /// Represents a single fish survey visit record from the dataset.
    /// </summary>
    public class FishVisitRecord
    {
        /// <summary>
        /// Gets or sets the visit date.
        /// </summary>
        public string VisitDate { get; set; }

        /// <summary>
        /// Gets or sets the site identification number.
        /// </summary>
        public int SiteIdentification { get; set; }

        /// <summary>
        /// Gets or sets the species name.
        /// </summary>
        public string Species { get; set; }

        /// <summary>
        /// Gets or sets the fish count.
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// FishVisitRecord constructor.
        /// </summary>
        /// <param name="visitDate">Visit date</param>
        /// <param name="siteIdentification">Site ID</param>
        /// <param name="species">Species name</param>
        /// <param name="count">Fish count</param>
        public FishVisitRecord(string visitDate, int siteIdentification, string species, int count)
        {
            VisitDate = visitDate;
            SiteIdentification = siteIdentification;
            Species = species;
            Count = count;
        }

        /// <summary>
        /// Returns a formatted string representation of the record.
        /// </summary>
        /// <returns>Formatted record string</returns>
        public override string ToString()
        {
            return $"{VisitDate} | Site {SiteIdentification} | {Species} | Count: {Count}";
        }
    }
}