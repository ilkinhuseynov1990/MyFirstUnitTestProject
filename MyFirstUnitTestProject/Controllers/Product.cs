using Microsoft.AspNetCore.Mvc;
using MyFirstUnitTestProject.Data;
using MyFirstUnitTestProject.Repositories;

namespace MyFirstUnitTestProject.Controllers
{
    public class Product : Controller
    {
        public IActionResult Index([FromServices] IProduct product, int id)
        {
            try
            {
                // int id = 90;
                var pro = product.GetProduct(id);
                return Content(pro.ProductDescription!);
            }
            catch (Exception ex)
            {

                return Content(ex.Message);
            }

        }
    }
}
