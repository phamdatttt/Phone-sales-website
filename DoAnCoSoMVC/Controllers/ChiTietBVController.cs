using DoAnCoSoMVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DoAnCoSoMVC.Controllers
{
    public class ChiTietBVController : Controller
    {
        // GET: ChiTietBV
        public ActionResult Index(string id)
        {
            DB_BanHangOnline Spshop = new DB_BanHangOnline();
            BaiViet x = Spshop.BaiViets.Where(m => m.maBV.Equals(id)).First<BaiViet>();
            return View(x);
        }
    }
}