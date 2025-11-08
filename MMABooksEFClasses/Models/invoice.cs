using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace MMABooksEFClasses.Models
{
    [Index(nameof(CustomerID), Name = "FK_Invoices_Customers")]
    public partial class invoice
    {
        public invoice()
        {
            invoicelineitems = new HashSet<invoicelineitem>();
        }

        [Key]
        public int InvoiceID { get; set; }
        public int CustomerID { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime InvoiceDate { get; set; }
        public decimal ProductTotal { get; set; }
        public decimal SalesTax { get; set; }
        public decimal Shipping { get; set; }
        public decimal InvoiceTotal { get; set; }

        [ForeignKey(nameof(CustomerID))]
        [InverseProperty(nameof(customer.invoices))]
        public virtual customer Customer { get; set; }
        [InverseProperty(nameof(invoicelineitem.Invoice))]
        public virtual ICollection<invoicelineitem> invoicelineitems { get; set; }
    }
}
