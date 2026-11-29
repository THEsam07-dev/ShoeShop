using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoeShop.ViewModels
{
    public class ProductViewModel
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }
        public string Composition { get; set; }
        public string ManufactureName { get; set; }
        public string CategoryName { get; set; }
        public decimal Price { get; set; }
        public decimal FinalPrice { get; set; }
        public int TotalQuantity { get; set; }
        public string SizeRange { get; set; }

        public string AvailabilityStatus => TotalQuantity > 0 ? "В наличии" : "Нет в наличии";
    }
}
