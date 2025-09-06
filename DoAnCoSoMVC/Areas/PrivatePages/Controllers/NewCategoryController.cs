using DoAnCoSoMVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DoAnCoSoMVC.Areas.PrivatePages.Controllers
{
    public class NewCategoryController : Controller
    {
        private static bool isUpdate = false;
        // GET: PrivatePages/NewCategory
        [HttpGet]
        public ActionResult Index()
        {
            List<LoaiSP> l = new DB_BanHangOnline().LoaiSPs.OrderBy(x => x.tenLoai).ToList<LoaiSP>();
            ViewData["DsLoai"] = l;
            return View();
        }
        [HttpPost]
        public ActionResult Index(LoaiSP x)
        {
            DB_BanHangOnline shop = new DB_BanHangOnline();
            if (!isUpdate)
                shop.LoaiSPs.Add(x);
            else
            {
                LoaiSP y = shop.LoaiSPs.Find(x.maLoai);
                y.tenLoai = x.tenLoai;
                y.ghiChu = x.ghiChu;
                isUpdate = false;
            }
            shop.SaveChanges();
            if (ModelState.IsValid)
                ModelState.Clear();
            ViewData["DsLoai"] = shop.LoaiSPs.OrderBy(z => z.tenLoai).ToList<LoaiSP>();
            return View("Index");
        }
        [HttpPost]
        public ActionResult Delete(string loaiCanXoa)
        {
            DB_BanHangOnline shop = new DB_BanHangOnline();
            int ma = int.Parse(loaiCanXoa);
            LoaiSP x = shop.LoaiSPs.Find(ma);
            shop.LoaiSPs.Remove(x);
            shop.SaveChanges();
            ViewData["DsLoai"] = shop.LoaiSPs.OrderBy(z => z.tenLoai).ToList<LoaiSP>();
            return View("Index");
        }
        [HttpPost]
        public ActionResult Update(string loaiCanSua)
        {
            DB_BanHangOnline shop = new DB_BanHangOnline();
            int ma = int.Parse(loaiCanSua);
            LoaiSP x = shop.LoaiSPs.Find(ma);
            isUpdate = true;
            ViewData["DsLoai"] = shop.LoaiSPs.OrderBy(z => z.tenLoai).ToList<LoaiSP>();
            return View("Index", x);
        }
    }
}