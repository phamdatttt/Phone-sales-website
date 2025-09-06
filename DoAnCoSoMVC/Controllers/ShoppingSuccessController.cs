using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using DoAnCoSoMVC.Models;

namespace DoAnCoSoMVC.Controllers
{
    public class ShoppingSuccessController : Controller
    {
        // GET: ShoppingSuccess
        public ActionResult Index()
        {
            ShoppingCart gh = Session["Cart"] as ShoppingCart;
            ViewData["Cart"] = gh;
            Session["Cart"] = new ShoppingCart();
            return View();
        }
    }
}