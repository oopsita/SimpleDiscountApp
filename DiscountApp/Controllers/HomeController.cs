using System.Diagnostics;
using DiscountApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace DiscountApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;

        }


        public IActionResult Welcome(string name, int score)
        {
            ViewBag.Name = name;
            ViewBag.Score = score;
            ViewBag.Message = score > 50  ? " خیلی عالی بود" : "بیشتر تلاش کن";
            return View();
        }

        public IActionResult Discount(decimal price, bool IsPremium)
        {
            decimal Discountrate = 0;
            if (price > 100 && IsPremium)
                Discountrate = 0.25m;
            else if (price > 100 && !IsPremium)
                Discountrate = 0.10m;
            else Discountrate = 0;

            decimal Discountamount = price * Discountrate;
            decimal Finalprice = price - Discountamount;


            ViewBag.price = price;
            ViewBag.Discountrate = Discountrate;
            ViewBag.Discountamount = Discountamount;
            ViewBag.Finalprice = Finalprice;


            return View();

        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
