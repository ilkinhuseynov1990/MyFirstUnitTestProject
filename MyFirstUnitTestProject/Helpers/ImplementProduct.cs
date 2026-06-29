using MyFirstUnitTestProject.Data;
using MyFirstUnitTestProject.Models;
using MyFirstUnitTestProject.Repositories;

namespace MyFirstUnitTestProject.Helpers
{
    public class ImplementProduct : IProduct
    {
        private AppDbContext _appDbContext;

        public ImplementProduct(AppDbContext dbContext)
        {
            _appDbContext = dbContext;
        }
        public void AddProduct()
        {
            throw new NotImplementedException();
        }

        public Products GetProduct(int id)
        {
            var product = _appDbContext.Products.FirstOrDefault(p => p.Id == id);
            if (product is not null)
                return product;

            throw new Exception("Product is not Found");
        }

        public List<Products> GetProducts()
        {
            throw new NotImplementedException();
        }

        public Products Update(int id)
        {
            throw new NotImplementedException();
        }
    }
}
