using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Threading.Tasks;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using u23582619_HW03.Models;

namespace u23582619_HW03.Controllers
{
    public class MaintainController : Controller
    {
        private readonly BikeStoresEntities db = new BikeStoresEntities();

        public async Task<ActionResult> Index()
        {
            var vm = new MaintainVM
            {
                Staff = await db.staffs.AsNoTracking().ToListAsync(),
                Customers = await db.customers.AsNoTracking().ToListAsync(),
                Products = await db.products
                                     .Include(p => p.brand)
                                     .Include(p => p.category)
                                     .AsNoTracking()
                                     .ToListAsync(),

                // dropdown sources
                Stores = await db.stores.AsNoTracking().ToListAsync(),
                Managers = await db.staffs.AsNoTracking().ToListAsync(),
                Brands = await db.brands.AsNoTracking().ToListAsync(),
                Categories = await db.categories.AsNoTracking().ToListAsync()
            };

            return View(vm);
        }
    }

}