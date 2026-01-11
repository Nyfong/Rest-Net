using MyWebApi.Models;

using Microsoft.AspNetCore.Mvc;

namespace MyWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private static readonly List<Product> Products = new List<Product>
    {
        new Product { Id = 1, Name = "Laptop", Price = 99} ,
        new Product { Id = 2, Name = "Smartphone", Price = 499.99M }

    };


    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetProducts()
        {
            return Ok(Products);  
        }

    }

}