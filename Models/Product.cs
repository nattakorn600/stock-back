using stock_test_api.Models;
using System.ComponentModel.DataAnnotations;

namespace stock_test_api.Models
{
    public class Product
    {
        [Key]
        public int Product_Id { get; set; }
        public string Product_Name { get; set; } = null!;
        public decimal Unit_Price { get; set; }
    }

}
