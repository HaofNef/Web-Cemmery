using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebQuanAo.Models;

namespace WebQuanAo.Controllers
{
    public class ProductController : Controller
    {
        DBSportStoreEntities2 database = new DBSportStoreEntities2();

        // GET: Product
        public ActionResult Index(string name)
        {
            if (name == null)
                return View(database.Products.ToList());
            else
                return View(database.Products.Where(s => s.NamePro.Contains(name)).ToList());
        }
        public ActionResult Index2()
        {
            return View(database.Products.ToList());
        }
        public ActionResult Create()
        {
            Products product = new Products();
            return View(product);
        }
        [HttpPost]
        public ActionResult Create(Products product)
        {
            try
            {
                if (product.UploadImage != null)
                {
                    string filename = Path.GetFileNameWithoutExtension(product.UploadImage.FileName);
                    String exten = Path.GetExtension(product.UploadImage.FileName);
                    filename = filename + exten;
                    product.ImagePro = "~/Content/images/" + filename;
                    product.UploadImage.SaveAs(Path.Combine(Server.MapPath("~/Content/images/"), filename));
                }
                database.Products.Add(product);
                database.SaveChanges();
                return RedirectToAction("Index");
            }
            catch { return View(); }
        }
        public ActionResult SelectCate()
        {
            Category se_cate = new Category();
            se_cate.ListCate = database.Category.ToList<Category>();
            return PartialView(se_cate);
        }
        public ActionResult Delete(int id)
        {
            return View(database.Products.Where(s => s.ProductID == id).FirstOrDefault());
        }
        [HttpPost]
        public ActionResult Delete(int id, Products product)
        {
            try
            {
                product = database.Products.Where(s => s.ProductID == id).FirstOrDefault();
                database.Products.Remove(product);
                database.SaveChanges();
                return RedirectToAction("Index2");
            }
            catch
            {
                return Content("This data is using in other table, Error Deletel!");
            }
        }
        public ActionResult Edit(int id)
        {
            return View(database.Products.Where(s => s.ProductID == id).FirstOrDefault());
        }
        [HttpPost]
        public ActionResult Edit(Products product)
        {
            database.Entry(product).State = System.Data.Entity.EntityState.Modified;
            database.SaveChanges();
            return RedirectToAction("Index2");
        }
        public ActionResult Details(int id)
        {
            return View(database.Products.Where(s => s.ProductID == id).FirstOrDefault());
        }
    }
}