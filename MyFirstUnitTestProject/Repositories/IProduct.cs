using MyFirstUnitTestProject.Models;

namespace MyFirstUnitTestProject.Repositories
{
    public interface IProduct
    {
        void AddProduct();

        Products GetProduct(int id);

        List<Products> GetProducts();

        Products Update(int id);
    }
}
