/*
 * Course: CST8002_030 – Programming Language Research
 * Professor: Stanley Pieda
 * Due Date: February 22, 2026
 * Author: Nikita Sakunov
 *
 * Description:
 * Business Layer of the application.
 * Manages in-memory data and coordinates operations
 * between the Presentation Layer and Persistence Layer.
 *
 * References:
 * [1] Microsoft, "C# Classes", https://learn.microsoft.com
*/

using System.Collections.Generic;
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
    }
}