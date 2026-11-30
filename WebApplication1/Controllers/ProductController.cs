using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ProductController: Controller
    {
        // https:localhost/Products/Index 
       
        /*
        public IActionResult Index()
        {
           

           return View();

        }
        */


        
       ////Product/Index       
        public ViewResult Index()
        {

            return View();

        }


        public JsonResult GetProducts()
        {
            List<Product> products = new List<Product>
            {
                new Product() { Id = 1, Name = "P1" },
                new Product() { Id = 2, Name = "P2" },
                new Product() { Id = 3, Name = "P3" }
            };
            return Json(products);
        }

        public RedirectToActionResult Redirect()
        {
            return RedirectToAction(nameof(GetProducts));
        }

        public ContentResult Content()
        {
            return Content("<h1>Hello from Content Result</h1>", "text/html");
        }

        public RedirectResult RedirectFacebook()
        {
            return Redirect("https//www.facebook.com");
        }
    }
}
