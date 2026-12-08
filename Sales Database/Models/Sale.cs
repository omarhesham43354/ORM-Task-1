using Sales_Database.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Sales_Database.Models
{
    internal class Sale
    {
        public int SaleId { get; set; }
        
        public DateTime Date { get; set; }

        public int CustomerId { get; set; }
        [ForeignKey(nameof(CustomerId))]
        public Customer Customer { get; set; }

        public int ProductId { get; set; }
        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }

        public int StoretId { get; set; }
        [ForeignKey(nameof(StoretId))]
        public Store Store { get; set; }


    }
}
