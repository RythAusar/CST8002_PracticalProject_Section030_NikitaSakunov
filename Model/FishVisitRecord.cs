/*
 * Course: CST8002_030 – Programming Language Research
 * Professor: Stanley Pieda
 * Due Date: February 22, 2026
 * Author: Nikita Sakunov
 *
 * Description:
 * Model (DTO) representing a fish visit record.
 * Stores data parsed from the CSV dataset.
 *
 * References:
 * [1] Microsoft, "C# Classes", https://learn.microsoft.com
*/

using System;

namespace PracticalProject1.Model
{
    /// <summary>
    /// Represents a single fish visit record from the dataset.
    ///
    /// This class acts as a Data Transfer Object (DTO) that holds
    /// information about a fish survey visit, including visit date,
    /// site identifier, species name, and fish count.
    /// </summary>
    public class FishVisitRecord
    {
        /// <summary>
        /// Gets or sets the visit date of the fish survey.
        /// </summary>
        public string VisitDate { get; set; }

        /// <summary>
        /// Gets or sets the site identifier where the survey occurred.
        /// </summary>
        public int SiteId { get; set; }

        /// <summary>
        /// Gets or sets the species of fish recorded.
        /// </summary>
        public string Species { get; set; }

        /// <summary>
        /// Gets or sets the number of fish counted.
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// Initializes a new instance of the FishVisitRecord class.
        /// </summary>
        /// <param name="visitDate">The date of the visit.</param>
        /// <param name="siteId">The site identification number.</param>
        /// <param name="species">The species of fish recorded.</param>
        /// <param name="count">The number of fish counted.</param>
        public FishVisitRecord(string visitDate, int siteId, string species, int count)
        {
            VisitDate = visitDate;
            SiteId = siteId;
            Species = species;
            Count = count;
        }

        /// <summary>
        /// Returns a formatted string representation of the fish visit record.
        /// </summary>
        /// <returns>
        /// A human-readable string containing visit date, site ID,
        /// species, and count.
        /// </returns>
        public override string ToString()
        {
            return $"{VisitDate} | Site {SiteId} | {Species} | Count: {Count}";
        }

        /// <summary>
        /// Converts the record into a comma-separated (CSV) format string.
        /// </summary>
        /// <returns>
        /// A string formatted as: VisitDate,SiteId,Species,Count
        /// </returns>
        public string ToCsv()
        {
            return $"{VisitDate},{SiteId},{Species},{Count}";
        }
    }
}
