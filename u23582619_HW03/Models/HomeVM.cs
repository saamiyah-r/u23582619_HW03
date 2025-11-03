using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace u23582619_HW03.Models
{
    public class ProductRow
    {
        public int product_id { get; set; }
        public string product_name { get; set; }
        public string brand_name { get; set; }
        public string category_name { get; set; }
        public short model_year { get; set; }
        public decimal list_price { get; set; }
    }

    public class HomeVM
    {
        public IEnumerable<staff> Staff { get; set; }
        public IEnumerable<customer> Customers { get; set; }
        public IEnumerable<ProductRow> Products { get; set; }

        public int? BrandId { get; set; }
        public int? CategoryId { get; set; }

        public IEnumerable<brand> Brands { get; set; }
        public IEnumerable<category> Categories { get; set; }
    }
}