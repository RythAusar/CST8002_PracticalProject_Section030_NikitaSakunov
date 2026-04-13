/*
 * Course: CST8002_030 – Programming Language Research
 * Professor: Stanley Pieda
 * Due Date: April 2026
 * Author: Nikita Sakunov
 *
 * Description:
 * Business Layer of the application.
 * Manages in-memory data and coordinates operations
 * between the Presentation Layer and Persistence Layer.
 *
 * PP03 Addition:
 * Sort() method uses LINQ OrderBy / OrderByDescending to sort
 * the in-memory List<FishVisitRecord> by a chosen column.
 * Sorting is performed entirely in C# using the built-in
 * System.Linq API.
 *
 * PP04 Addition:
 * Search() method uses LINQ Where() with multiple optional predicates
 * to filter records by any combination of: Visit Date, Site ID,
 * Species, Min Count, and Max Count. Fields passed as null are ignored.
 * The search does NOT modify the in-memory collection — it returns
 * a new filtered list.
 *
 * References:
 * [1] Microsoft, "C# Classes", https://learn.microsoft.com
 * [2] Microsoft, "Enumerable.OrderBy Method", https://learn.microsoft.com
 * [3] Microsoft, "Enumerable.Where Method", https://learn.microsoft.com
*/

using System.Collections.Generic;
using System.Linq;
using PracticalProject1.Model;
using PracticalProject1.Persistence;

namespace PracticalProject1.Business
{
    /// <summary>
    /// Provides business logic and in-memory management
    /// of FishVisitRecord objects.
    ///
    /// Acts as an intermediary between the Presentation
    /// Layer and the Persistence Layer.
    /// </summary>
    public class FishVisitService
    {
        /// <summary>
        /// Sequential data structure that stores fish visit records in memory.
        /// </summary>
        private List<FishVisitRecord> records;

        /// <summary>
        /// Repository responsible for file input/output operations.
        /// </summary>
        private readonly FishVisitRepository repository;

        /// <summary>
        /// Initializes a new instance of the FishVisitService class.
        /// Creates the repository object and initializes the in-memory list.
        /// </summary>
        public FishVisitService()
        {
            repository = new FishVisitRepository();
            records = new List<FishVisitRecord>();
        }

        /// <summary>
        /// Loads fish visit records from a CSV file and
        /// replaces the current in-memory collection.
        /// </summary>
        /// <param name="path">The file path of the dataset.</param>
        public void Load(string path)
        {
            records = repository.LoadFromFile(path);
        }

        /// <summary>
        /// Persists the current in-memory records to a new CSV file
        /// using a GUID-generated filename.
        /// </summary>
        public void Save()
        {
            repository.SaveToFile(records);
        }

        /// <summary>
        /// Retrieves all records currently stored in memory.
        /// </summary>
        /// <returns>A list of FishVisitRecord objects.</returns>
        public List<FishVisitRecord> GetAll() => records;

        /// <summary>
        /// Retrieves a single record based on its index.
        /// </summary>
        /// <param name="index">The position of the record in the list.</param>
        /// <returns>The selected FishVisitRecord object.</returns>
        public FishVisitRecord Get(int index) => records[index];

        /// <summary>
        /// Adds a new fish visit record to the in-memory list.
        /// </summary>
        /// <param name="record">The FishVisitRecord object to add.</param>
        public void Add(FishVisitRecord record) => records.Add(record);

        /// <summary>
        /// Updates an existing record at a specified index.
        /// </summary>
        /// <param name="index">The index of the record to update.</param>
        /// <param name="updatedRecord">The updated FishVisitRecord object.</param>
        public void Update(int index, FishVisitRecord updatedRecord)
        {
            records[index] = updatedRecord;
        }

        /// <summary>
        /// Removes a record from the in-memory list at a specified index.
        /// </summary>
        /// <param name="index">The index of the record to remove.</param>
        public void Delete(int index)
        {
            records.RemoveAt(index);
        }

        /// <summary>
        /// Sorts the in-memory list by the specified column using LINQ.
        ///
        /// Uses OrderBy for ascending order and OrderByDescending for
        /// descending order. Sorting is performed in C# via the built-in
        /// System.Linq API — no SQL is used.
        /// </summary>
        /// <param name="column">
        /// The column to sort by. Accepted values:
        /// "visitdate", "siteid", "species", "count".
        /// </param>
        /// <param name="descending">
        /// If true, sorts in descending order. If false, ascending.
        /// </param>
        public void Sort(string column, bool descending)
        {
            records = column.ToLower() switch
            {
                "visitdate" => descending
                    ? records.OrderByDescending(r => r.VisitDate).ToList()
                    : records.OrderBy(r => r.VisitDate).ToList(),

                "siteid" => descending
                    ? records.OrderByDescending(r => r.SiteId).ToList()
                    : records.OrderBy(r => r.SiteId).ToList(),

                "species" => descending
                    ? records.OrderByDescending(r => r.Species).ToList()
                    : records.OrderBy(r => r.Species).ToList(),

                "count" => descending
                    ? records.OrderByDescending(r => r.Count).ToList()
                    : records.OrderBy(r => r.Count).ToList(),

                _ => records.OrderBy(r => r.VisitDate).ToList()
            };
        }

        /// <summary>
        /// PP04 Feature: Searches/filters the in-memory records by multiple
        /// columns simultaneously using LINQ Where() predicate chaining.
        ///
        /// Each parameter is optional (nullable). If a parameter is null or
        /// empty, that column is not used as a filter criterion. All supplied
        /// filters must match for a record to appear in the results (AND logic).
        ///
        /// The in-memory collection is NOT modified. A new filtered list is returned.
        /// </summary>
        /// <param name="visitDate">
        /// Optional partial or full date string to match against VisitDate
        /// (case-insensitive, substring match).
        /// </param>
        /// <param name="siteId">
        /// Optional Site ID integer to match exactly.
        /// </param>
        /// <param name="species">
        /// Optional species name to match against Species
        /// (case-insensitive, substring match).
        /// </param>
        /// <param name="minCount">
        /// Optional minimum Count value (inclusive).
        /// </param>
        /// <param name="maxCount">
        /// Optional maximum Count value (inclusive).
        /// </param>
        /// <returns>
        /// A new List of FishVisitRecord objects that satisfy all
        /// supplied filter conditions.
        /// </returns>
        public List<FishVisitRecord> Search(
            string visitDate,
            int? siteId,
            string species,
            int? minCount,
            int? maxCount)
        {
            IEnumerable<FishVisitRecord> query = records;

            // Filter by Visit Date (case-insensitive substring match)
            if (!string.IsNullOrEmpty(visitDate))
                query = query.Where(r => r.VisitDate.Contains(visitDate, System.StringComparison.OrdinalIgnoreCase));

            // Filter by Site ID (exact match)
            if (siteId.HasValue)
                query = query.Where(r => r.SiteId == siteId.Value);

            // Filter by Species (case-insensitive substring match)
            if (!string.IsNullOrEmpty(species))
                query = query.Where(r => r.Species.Contains(species, System.StringComparison.OrdinalIgnoreCase));

            // Filter by minimum Count (inclusive)
            if (minCount.HasValue)
                query = query.Where(r => r.Count >= minCount.Value);

            // Filter by maximum Count (inclusive)
            if (maxCount.HasValue)
                query = query.Where(r => r.Count <= maxCount.Value);

            return query.ToList();
        }
    }
}
