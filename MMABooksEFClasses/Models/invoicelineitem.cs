using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace MMABooksEFClasses.Models
{
    [Index(nameof(ProductCode), Name = "FK_InvoiceLineItems_Products")]
    public partial class invoicelineitem
    {
        [Key]
        public int InvoiceID { get; set; }
        [Key]
        [StringLength(10)]
        public string ProductCode { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal ItemTotal { get; set; }

        [ForeignKey(nameof(InvoiceID))]
        [InverseProperty(nameof(invoice.invoicelineitems))]
        public virtual invoice Invoice { get; set; }
        [ForeignKey(nameof(ProductCode))]
        [InverseProperty(nameof(product.invoicelineitems))]
        public virtual product ProductCodeNavigation { get; set; }
    }
}
