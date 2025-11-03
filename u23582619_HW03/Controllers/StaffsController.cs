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
using System.Data.Entity.Infrastructure;

namespace u23582619_HW03.Controllers
{
    public class StaffsController : Controller
    {
        private BikeStoresEntities db = new BikeStoresEntities();

        // GET: Staffs
        public async Task<ActionResult> Index()
        {
            return View(await db.staffs.ToListAsync());
        }

        // GET: Staffs/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var staff = await db.staffs.FindAsync(id);
            if (staff == null) return HttpNotFound();
            return View(staff);
        }

        // GET: Staffs/Create
        public ActionResult Create() => View();

        // POST: Staffs/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "first_name,last_name,email,phone,active,store_id,manager_id")] staff staff)
        {
            if (!ModelState.IsValid) return View(staff);
            db.staffs.Add(staff);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // GET: Staffs/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var staff = await db.staffs.FindAsync(id);
            if (staff == null) return HttpNotFound();
            return View(staff);
        }

        // POST: Staffs/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "staff_id,first_name,last_name,email,phone,active,store_id,manager_id")] staff staff)
        {
            if (!ModelState.IsValid) return View(staff);
            db.Entry(staff).State = EntityState.Modified;
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // GET: Staffs/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var staff = await db.staffs.FindAsync(id);
            if (staff == null) return HttpNotFound();
            return View(staff);
        }

        // POST: Staffs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            var staff = await db.staffs.FindAsync(id);
            if (staff == null)
            {
                TempData["Error"] = "Staff not found.";
                return RedirectToAction("Index");
            }

            var subs = await db.staffs.Where(s => s.manager_id == id).ToListAsync();
            foreach (var s in subs)
                s.manager_id = null;

            db.staffs.Remove(staff);

            try
            {
                await db.SaveChangesAsync();
                TempData["Ok"] = "Staff deleted.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Could not delete staff because of related data.";
            }

            return RedirectToAction("Index");
        }


    }
}
