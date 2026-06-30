using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MyFirstUnitTestProject.Data;
using MyFirstUnitTestProject.Helpers;
using MyFirstUnitTestProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstUnitTestProject_Test.Repository
{
    public class ProductRepositoryTests
    {
        private async Task<AppDbContext> GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>().
                UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;

            var dbContext = new AppDbContext(options);

            dbContext.Database.EnsureCreated();

            if (await dbContext.Products.CountAsync() == 0)
            {
                Products products = new Products
                {
                    Id = 1,
                    ProductName = "RTX 50",
                    ProductDescription = "New VideoCart"
                };

                dbContext.Products.Add(products);
                await dbContext.SaveChangesAsync();
            }
            return dbContext;
        }


        [Fact]
        public async Task ImplementProduct_Add_Returns_Bool()
        {

            //Arrange
            var porduct = new Products { Id = 2, ProductName = "RTX 600", ProductDescription = "New Videocart" };
            var database = await GetDbContext();
            var repository = new ImplementProduct(database);

            //Act
            var actyally = repository.AddProduct(porduct);

            //Assert
            actyally.Should().BeTrue();

        }

        [Fact]
        public async Task ImplementProduct_GetByIdAsync_ReturnsPorduct()
        {
            //Arrange
            int id = 1;
            var database = await GetDbContext();
            var repository = new ImplementProduct(database);

            //Act
            var actyally = repository.GetProduct(id);

            //Assert
            actyally.Should().BeOfType<Products>();
        }
    }
}
