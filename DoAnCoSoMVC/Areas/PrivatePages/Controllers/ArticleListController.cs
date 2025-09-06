using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using DoAnCoSoMVC.Models;

namespace DoAnCoSoMVC.Areas.PrivatePages.Controllers
{
    public class ArticleListController : Controller
    {
        private static DB_BanHangOnline db = new DB_BanHangOnline();
        // GET: PrivatePages/ArticleList
        [HttpGet]
        public ActionResult Index()
        {
            capNhatGiaoDien();
            return View();
        }
        [HttpPost]
        public ActionResult Delete(string maBV)
        {
            BaiViet bv = db.BaiViets.Find(maBV);
            db.BaiViets.Remove(bv);
            db.SaveChanges();
            capNhatGiaoDien();
            return View("Index");
        }
        [HttpPost]
        public ActionResult Active(string maBV)
        {
            BaiViet bv = db.BaiViets.Find(maBV);
            if(bv.daDuyet == true)
            {
                bv.daDuyet = false;
            }else
            {
                bv.daDuyet = true;
            }
            db.SaveChanges();
            capNhatGiaoDien();
            return View("Index");
        }
        private void capNhatGiaoDien()
        {
            List<BaiViet> bv = db.BaiViets.ToList<BaiViet>();
            ViewData["DanhSachBV"] = bv;
        }
    }
}