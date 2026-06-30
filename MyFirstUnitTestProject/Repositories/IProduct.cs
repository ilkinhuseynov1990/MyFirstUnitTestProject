using MyFirstUnitTestProject.Models;

namespace MyFirstUnitTestProject.Repositories
{
    public interface IProduct
    {
        bool AddProduct(Products pro);

        Products GetProduct(int id);

        List<Products> GetProducts();

        Products Update(int id);
    }
}
