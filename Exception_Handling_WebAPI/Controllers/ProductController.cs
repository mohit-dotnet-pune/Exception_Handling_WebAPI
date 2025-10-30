using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileSystemGlobbing;
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Exception_Handling_WebAPI.Controllers
{
        /* 
         Execution Flow

        Request
          ↓
        [ CustomExceptionMiddleware ]  ← catches all exceptions
          ↓
        [Routing Middleware]
          ↓
        [Authorization Middleware]
          ↓
        [Controller / Action Method]  ← exception might occur here
          ↑
        Exception bubbles up
          ↑
        Caught by CustomExceptionMiddleware
          ↓
        Formatted JSON Error Response → Client
        */


    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        [HttpGet("{id}")]
        public IActionResult GetProduct(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Product ID must be greater than zero.");

            // Simulate DB data
            var products = new[]
            {
                new { Id = 1, Name = "Laptop", Price = 60000 },
                new { Id = 2, Name = "Smartphone", Price = 20000 }
            };

            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                throw new KeyNotFoundException("Product not found.");

            return Ok(product);
        }
    }
}
