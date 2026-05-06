using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class UsersController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();
        public ViewResult Index()
        {
            var products = context.Users.ToList();
            return View("Index");
        }
        public ViewResult Create()
        {
            return View("Create");
        }
        public ViewResult Store(User request)
        {
            context.Users.Add(request);
            context.SaveChanges();
            return View("Create");

        }
    }
}
