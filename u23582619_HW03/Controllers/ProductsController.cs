using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using u23582619_HW03.Models;

namespace u23582619_HW03.Controllers
{
    public class ProductsController : Controller
    {
        private readonly BikeStoresEntities db = new BikeStoresEntities();

        // GET: Products
        public async Task<ActionResult> Index()
        {
            // include brand & category so names show in the list
            var products = db.products.Include(p => p.brand).Include(p => p.category);
            return View(await products.AsNoTracking().ToListAsync());
        }

        // GET: Products/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var product = await db.products.FindAsync(id);
            if (product == null) return HttpNotFound();
            return View(product);
        }

        // GET: Products/Create
        public ActionResult Create()
        {
            ViewBag.brand_id = new SelectList(db.brands.AsNoTracking().ToList(), "brand_id", "brand_name");
            ViewBag.category_id = new SelectList(db.categories.AsNoTracking().ToList(), "category_id", "category_name");
            return View();
        }

        // POST: Products/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "product_name,brand_id,category_id,model_year,list_price")] product model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.brand_id = new SelectList(db.brands, "brand_id", "brand_name", model.brand_id);
                ViewBag.category_id = new SelectList(db.categories, "category_id", "category_name", model.category_id);
                return View(model);
            }
            db.products.Add(model);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // GET: Products/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var product = await db.products.FindAsync(id);
            if (product == null) return HttpNotFound();

            ViewBag.brand_id = new SelectList(db.brands.AsNoTracking().ToList(), "brand_id", "brand_name", product.brand_id);
            ViewBag.category_id = new SelectList(db.categories.AsNoTracking().ToList(), "category_id", "category_name", product.category_id);
            return View(product);
        }

        // POST: Products/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "product_id,product_name,brand_id,category_id,model_year,list_price")] product model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.brand_id = new SelectList(db.brands, "brand_id", "brand_name", model.brand_id);
                ViewBag.category_id = new SelectList(db.categories, "category_id", "category_name", model.category_id);
                return View(model);
            }
            db.Entry(model).State = EntityState.Modified;
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // GET: Products/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var product = await db.products.FindAsync(id);
            if (product == null) return HttpNotFound();
            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            var product = await db.products.FindAsync(id);
            db.products.Remove(product);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
      }   
    }
