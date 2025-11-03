using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace u23582619_HW03.Models
{
    public class MaintainVM
    {
        public IEnumerable<staff> Staff { get; set; }
        public IEnumerable<customer> Customers { get; set; }
        public IEnumerable<product> Products { get; set; }
        public IEnumerable<store> Stores { get; set; }
        public IEnumerable<staff> Managers { get; set; }
        public IEnumerable<brand> Brands { get; set; }
        public IEnumerable<category> Categories { get; set; }

        public MaintainVM()
        {
            Staff = Enumerable.Empty<staff>();
            Customers = Enumerable.Empty<customer>();
            Products = Enumerable.Empty<product>();
            Stores = Enumerable.Empty<store>();
            Managers = Enumerable.Empty<staff>();
            Brands = Enumerable.Empty<brand>();
            Categories = Enumerable.Empty<category>();
        }
    }
}