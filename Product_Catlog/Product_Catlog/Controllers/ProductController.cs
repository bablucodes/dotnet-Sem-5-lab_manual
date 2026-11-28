
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Product_Catalog.Models;

namespace Product_Catalog.Controllers
{
    public class ProductController : Controller
    {
        private static List<Product> products = new List<Product>()
        {
            new Product
            {
                Id = 1,
                Name = "Laptop",
                Category = "Electronics",
                Price = 50000,
                Qty = 10,
                Details = "HP Laptop, 8GB RAM, 512GB SSD"
            },
            new Product
            {
                Id = 2,
                Name = "Mouse",
                Category = "Accessories",
                Price = 500,
                Qty = 25,
                Details = "Wireless Mouse with USB Receiver"
            },
            new Product
            {
                Id = 3,
                Name = "Keyboard",
                Category = "Accessories",
                Price = 1200,
                Qty = 15,
                Details = "Mechanical Keyboard with RGB"
            },
            new Product
            {
                Id = 4,
                Name = "Monitor",
                Category = "Electronics",
                Price = 10000,
                Qty = 8,
                Details = "24-inch Full HD LED Monitor"
            }
        };

        public ActionResult Index()
        {
            return View(products);
        }

        public ActionResult Details(int id)
        {
            Product product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return HttpNotFound();
            }

            return View(product);
        }
    }
}