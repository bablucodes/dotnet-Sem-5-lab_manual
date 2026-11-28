
namespace Product_Catalog.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Qty { get; set; }
        public string Details { get; set; }
    }
}