using Sales_Database.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Sales_Database.Models
{
    internal class Store
    {
        public int StoreId { get; set; }
        [MaxLength(100)]
        public string Name { get; set; }
        public int SaleId { get; set; }
        [ForeignKey(nameof(SaleId))]
        public Sale Sale { get; set; }
    }
}
