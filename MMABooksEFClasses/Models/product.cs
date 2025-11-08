using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace MMABooksEFClasses.Models
{
    public partial class product
    {
        public product()
        {
            invoicelineitems = new HashSet<invoicelineitem>();
        }

        [Key]
        [StringLength(10)]
        public string ProductCode { get; set; }
        [Required]
        [StringLength(50)]
        public string Description { get; set; }
        public decimal UnitPrice { get; set; }
        public int OnHandQuantity { get; set; }

        [InverseProperty(nameof(invoicelineitem.ProductCodeNavigation))]
        public virtual ICollection<invoicelineitem> invoicelineitems { get; set; }
    }
}
