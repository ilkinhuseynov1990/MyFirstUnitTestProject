using FakeItEasy;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using MyFirstUnitTestProject.Controllers;
using MyFirstUnitTestProject.Models;
using MyFirstUnitTestProject.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstUnitTestProject_Test.Controller
{
    public class ProductControllerTests
    {
        private IProduct _fakeProduct;
        private Product _ProductController;
        public ProductControllerTests()
        {
            /*
                Mocking - saxta obyektin yaranmasi demekdir.
            Bu saxta obyektin yaranmasi ile me funksionalligi test edirem 
            real database sorqu gondermeden.

            Test eden zaman real datalara ehtiyac yoxdur. amma fake muhiti yaratmaq lazimdir.
            Biz indi bunu etdik. Bizim realliqda ehtiyacimiz yoxdur production levelde olan koda 
            bir basa mudaxile edek. Bize fake datalarda kifayet edir. 
             */
            _fakeProduct = A.Fake<IProduct>(); // In this line we create Mocking App.


            _ProductController = new Product();

        }


        [Fact]
        public void ProductController_Index_ReturnsSingleProduct()
        {
            //Arrange.
            /*
             Bizim testimiz bilmir ki biz hansi obyekti qaytaracayiq
            ona gore biz mock elemeliyik.
            Birinci baxirik ki bizim method ne geriye qaytarmalidir onun
            sayesinde biz Mock edirik.
             */
            var product = A.Fake<Products>(); // Test edeceyimiz metodun return type hazirlayiriq.
            int productId = 6;
            A.CallTo(() => _fakeProduct.GetProduct(productId)).Returns(product);

            //Act.
            var actyally = _ProductController.Index(_fakeProduct , productId);
           
            //Assert. Object check.
            actyally.Should().NotBeNull();
            actyally.Should().BeOfType<ContentResult>();

        }


    }
}
