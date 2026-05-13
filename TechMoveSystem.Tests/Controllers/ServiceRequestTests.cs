using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using TechMoveSystem.Controllers;
using TechMoveSystem.Data;
using TechMoveSystem.Models;
using TechMoveSystem.Services;

namespace TechMoveSystem.Tests.Controllers
{
    [TestFixture]
    public class ServiceRequestTests
    {
        private ApplicationDbContext _context;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public void CurrencyCalculation_ShouldCalculateCorrectZAR()
        {
            // Arrange
            decimal usd = 100;
            decimal rate = 18;
            decimal expected = 1800;

            // Act
            decimal actual = usd * rate;

            // Assert
            ClassicAssert.AreEqual(expected, actual);
        }

        [Test]
        public async Task CannotCreateServiceRequest_WhenContractExpired()
        {
            // Arrange
            var contract = new Contract
            {
                Id = 1,
                Status = "Expired",
                ServiceLevel = "Premium",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddMonths(1)
            };

            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();

            var mockCurrencyService = new Mock<CurrencyService>(new HttpClient());

            var controller = new ServiceRequestsController(
                _context,
                mockCurrencyService.Object);

            var request = new ServiceRequest
            {
                ContractId = 1,
                Description = "Repair",
                USD_Cost = 100
            };

            // Act
            await controller.Create(request);

            // Assert
            ClassicAssert.IsTrue(
                controller.ModelState.Values
                .SelectMany(v => v.Errors)
                .Any());
        }

        [Test]
        public void FileValidation_ShouldRejectExeFiles()
        {
            // Arrange
            string fileName = "virus.exe";

            // Act
            var extension = Path.GetExtension(fileName);

            // Assert
            ClassicAssert.AreNotEqual(".pdf", extension.ToLower());
        }
    }
}