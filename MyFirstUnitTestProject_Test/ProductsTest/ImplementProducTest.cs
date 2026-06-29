using FakeItEasy;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using MyFirstUnitTestProject.Controllers;
using MyFirstUnitTestProject.Models;
using MyFirstUnitTestProject.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstUnitTestProject_Test.ProductsTest
{
    public class ImplementProducTest
    {
        private IProduct _product;

        public ImplementProducTest()
        {
            _product = A.Fake<IProduct>();
        }


        [Theory]
        [InlineData(1)]
        public void ImplementProduct_GetProduct_ReturnProduct(int a)
        {
            // Arrange;
            // 1. Arrange (Hazırlıq)
            // Controller-in içindəki pro.ProductDescription hissəsi xəta verməsin deyə obyekti tam doldururuq
            var fakeProduct = new Products
            {
                Id = 1,
                ProductName = "Rtx 500",
                ProductDescription = "Möhtəşəm qrafika kartı"
            };


            var fakeProduct1 = A.Fake<Products>(options => { 
                options.Should().NotBeNull();
                options.Should().BeOfType<Products>();
            });

            A.CallTo(() => _product.GetProduct(a)).Returns(fakeProduct);
            A.CallTo(() => _product.GetProduct(a)).Returns(fakeProduct1);
            //Act

            var controller = new Product();

            var result = controller.Index(_product, a) as ContentResult;
            //Assert
            Assert.NotNull(result);
            Assert.Equal("Möhtəşəm qrafika kartı", result.Content);
        }

        [Theory]
        [InlineData(5)]
        public void ImplementProduct_GetProduct_ReturnProductNull(int a)
        {
            //Arrange.
            var product = A.Fake<Products>();

            // A.CallTo(() => _product.GetProduct(a)).Returns((null!));
            A.CallTo(() => _product.GetProduct(a)).Returns(product);

            var controller = new Product();
            //Act;
            var actually = controller.Index(_product, a);
            //Assert
            Assert.IsType<ContentResult>(actually);
            Assert.Null(actually);

        }


        ////[Fact]
        //public void ImplementProduct_GetProduct_ReturnNull()
        //{
        //    // 1. Arrange (Hazırlıq)
        //    var fakeProductService = A.Fake<IProduct>();
        //    var controller = new Product();

        //    // FakeItEasy-yə deyirik: "Əgər 999 ID-si istənilərsə, geriyə NULL qaytar (yəni məhsul tapılmadı)"
        //    A.CallTo(() => fakeProductService.GetProduct(999)).Returns(null);

        //    // 2. Act (İcra etmə)
        //    // Controller-ə həm saxta servisimizi, həm də olmayan ID-ni ötürürük
        //    // (Qeyd: Əgər Controller metodunda id parametrini hələ əlavə etməmisənsə, mütləq əlavə etməlisən)
        //    var result = controller.Index(fakeProductService,999) as ContentResult;

        //    // 3. Assert (Doğrulama)
        //    Assert.NotNull(result);

        //    // Biz bilirik ki, pro null olanda pro.ProductDescription sətiri "Object reference not set to an instance of an object" xətası atacaq.
        //    // Controller də o xətanı catch ilə tutub ekrana yazdıracaq.
        //    Assert.Contains("Object reference not set", result.Content);

        //}
    }
}
