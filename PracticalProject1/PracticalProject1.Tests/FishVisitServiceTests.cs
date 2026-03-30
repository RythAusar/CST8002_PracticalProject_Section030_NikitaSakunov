/*
 * Course: CST8002_030 – Programming Language Research
 * Professor: Stanley Pieda
 * Due Date: February 22, 2026
 * Author: Nikita Sakunov
 *
 * Description:
 * MsTest file
 *
 * References:
 * [1] Microsoft, "C# Classes", https://learn.microsoft.com
*/

using Microsoft.VisualStudio.TestTools.UnitTesting;
using PracticalProject1.Business;
using PracticalProject1.Model;

namespace PracticalProject1.Tests
{
    /// <summary>
    /// Unit tests for FishVisitService business logic.
    /// </summary>
    [TestClass]
    public class FishVisitServiceTests
    {
        /// <summary>
        /// Tests that adding a record increases the in-memory list count
        /// and stores the correct data.
        /// </summary>
        [TestMethod]
        public void Add_Record_ShouldIncreaseCountAndStoreCorrectData()
        {
            // Arrange
            FishVisitService service = new FishVisitService();
            FishVisitRecord record = new FishVisitRecord("2026-02-01", 1, "Salmon", 10);

            // Act
            service.Add(record);

            // Assert
            Assert.AreEqual(1, service.GetAll().Count);
            Assert.AreEqual("Salmon", service.Get(0).Species);
            Assert.AreEqual(10, service.Get(0).Count);
        }
    }
}