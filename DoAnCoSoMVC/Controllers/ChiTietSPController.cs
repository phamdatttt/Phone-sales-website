using DoAnCoSoMVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DoAnCoSoMVC.Controllers
{
    public class ChiTietSPController : Controller
    {
        public ActionResult Index(string id)
        {
            DB_BanHangOnline shopTraicay = new DB_BanHangOnline();
            SanPham x = shopTraicay.SanPhams.Where(m => m.maSP.Equals(id)).First<SanPham>();
            return View(x);
        }
    }
}