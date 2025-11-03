using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using u23582619_HW03.Models;

namespace u23582619_HW03.Controllers
{
    public class HomeController : Controller
    {
        private readonly BikeStoresEntities db = new BikeStoresEntities();

        // /Home/Index : merged page + filters
        public async Task<ActionResult> Index(int? brandId, int? categoryId)
        {
            var staffQ = db.staffs.AsNoTracking();
            var custQ = db.customers.AsNoTracking();

            var prodQ =
                from p in db.products
                join b in db.brands on p.brand_id equals b.brand_id
                join c in db.categories on p.category_id equals c.category_id
                select new ProductRow
                {
                    product_id = p.product_id,
                    product_name = p.product_name,
                    brand_name = b.brand_name,
                    category_name = c.category_name,
                    model_year = p.model_year,
                    list_price = p.list_price
                };

            if (brandId.HasValue)
                prodQ = prodQ.Where(x => db.brands.Any(b => b.brand_id == brandId && b.brand_name == x.brand_name));
            if (categoryId.HasValue)
                prodQ = prodQ.Where(x => db.categories.Any(c => c.category_id == categoryId && c.category_name == x.category_name));

            var vm = new HomeVM
            {
                Staff = await staffQ.ToListAsync(),
                Customers = await custQ.ToListAsync(),
                Products = await prodQ.AsNoTracking().ToListAsync(),
                Brands = await db.brands.AsNoTracking().ToListAsync(),
                Categories = await db.categories.AsNoTracking().ToListAsync(),
                BrandId = brandId,
                CategoryId = categoryId
            };

            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateStaff([Bind(Include = "first_name,last_name,email,phone,active,store_id,manager_id")] staff s)
        {
            if (ModelState.IsValid)
            {
                db.staffs.Add(s);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateCustomer([Bind(Include = "first_name,last_name,phone,email,street,city,state,zip_code")] customer c)
        {
            if (ModelState.IsValid)
            {
                db.customers.Add(c);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}