using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace stock_test_api.Models
{
    public class Stock
    {
        [Key]
        public int Stock_Id { get; set; }
        public int Product_Id { get; set; }
        public int Amount { get; set; }
    }

}
