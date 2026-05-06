using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class ProductsController : Controller
    {
        public ViewResult Index()
        {
            List<string> products = new List<string>(){
               "iphone 14" ,"iphone 16","iphone17" };
            return View("Index", products);
        }
        public ViewResult Test()
        {
            return View("Test");
        }
    }
}
