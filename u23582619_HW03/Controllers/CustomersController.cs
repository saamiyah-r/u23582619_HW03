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
    public class CustomersController : Controller
    {
        private readonly BikeStoresEntities db = new BikeStoresEntities();

        // GET: Customers
        public async Task<ActionResult> Index()
        {
            return View(await db.customers.AsNoTracking().ToListAsync());
        }

        // GET: Customers/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var customer = await db.customers.FindAsync(id);
            if (customer == null) return HttpNotFound();
            return View(customer);
        }

        // GET: Customers/Create
        public ActionResult Create() => View();

        // POST: Customers/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "first_name,last_name,phone,email,street,city,state,zip_code")] customer model)
        {
            if (!ModelState.IsValid) return View(model);
            db.customers.Add(model);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // GET: Customers/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var customer = await db.customers.FindAsync(id);
            if (customer == null) return HttpNotFound();
            return View(customer);
        }

        // POST: Customers/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "customer_id,first_name,last_name,phone,email,street,city,state,zip_code")] customer model)
        {
            if (!ModelState.IsValid) return View(model);
            db.Entry(model).State = EntityState.Modified;
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // GET: Customers/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var customer = await db.customers.FindAsync(id);
            if (customer == null) return HttpNotFound();
            return View(customer);
        }

        // POST: Customers/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            var customer = await db.customers.FindAsync(id);
            db.customers.Remove(customer);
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
