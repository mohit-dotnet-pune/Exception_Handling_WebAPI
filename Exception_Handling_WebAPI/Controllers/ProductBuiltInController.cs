using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Exception_Handling_WebAPI.Controllers
{

    /*
        Execution Flow


        Client Request: GET /api/productbuiltin/0
          ↓
        Controller executes → ArgumentException thrown
                  ↓
        app.UseExceptionHandler("/error") catches it
                  ↓
        Redirects internally to /error
                  ↓
        ErrorController.HandleError() runs
                  ↓
        Logs exception + returns Problem JSON
                  ↓
        Client gets { "status": 400, "title": "ArgumentException", ... }

     */
    [ApiController]
        [Route("api/[controller]")]
        public class ProductBuiltInController : ControllerBase
        {
            [HttpGet("{id}")]
            public IActionResult Get(int id)
            {
                if (id <= 0)
                    throw new ArgumentException("Invalid product ID.");

                var products = new[] {
                new { Id = 1, Name = "Laptop" },
                new { Id = 2, Name = "Phone" }
            };

                var product = products.FirstOrDefault(p => p.Id == id);
                if (product == null)
                    throw new KeyNotFoundException("Product not found.");

                return Ok(product);
            }
        }
}
