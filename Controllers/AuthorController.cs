using Microsoft.AspNetCore.Mvc;
using UPP.Data;
using UPP.Models;

namespace UPP.Controllers
{
    public class AuthorController : Controller
    {
        private readonly AppDBContext _context;

        public AuthorController(AppDBContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var authors = _context.Authors.ToList();
            return View("~/Views/Author/Index.cshtml", authors);
        }
    }
}
