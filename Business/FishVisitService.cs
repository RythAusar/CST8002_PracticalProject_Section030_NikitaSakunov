/*
 * Course: CST8002_030 – Programming Language Research
 * Professor: Stanley Pieda
 * Due Date: February 22, 2026
 * Author: Nikita Sakunov
 *
 * Description:
 * Business Layer
 *
 * References:
 * [1] Microsoft, "C# Classes", https://learn.microsoft.com
*/

using System.Collections.Generic;
using PracticalProject1.Model;
using PracticalProject1.Persistence;

namespace PracticalProject1.Business
{
    public class FishVisitService
    {
        private List<FishVisitRecord> records;
        private readonly FishVisitRepository repository;

        public FishVisitService()
        {
            repository = new FishVisitRepository();
            records = new List<FishVisitRecord>();
        }

        public void Load(string path)
        {
            records = repository.LoadFromFile(path);
        }

        public void Save()
        {
            repository.SaveToFile(records);
        }

        public List<FishVisitRecord> GetAll() => records;

        public FishVisitRecord Get(int index) => records[index];

        public void Add(FishVisitRecord record) => records.Add(record);

        public void Update(int index, FishVisitRecord updatedRecord)
        {
            records[index] = updatedRecord;
        }

        public void Delete(int index)
        {
            records.RemoveAt(index);
        }
    }
}