using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace MMABooksEFClasses.Models
{
    [Index(nameof(State), Name = "FK_Customers_States")]
    public partial class customer
    {
        public customer()
        {
            invoices = new HashSet<invoice>();
        }

        [Key]
        public int CustomerID { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        [Required]
        [StringLength(50)]
        public string Address { get; set; }
        [Required]
        [StringLength(20)]
        public string City { get; set; }
        [Required]
        [StringLength(2)]
        public string State { get; set; }
        [Required]
        [StringLength(15)]
        public string ZipCode { get; set; }

        [ForeignKey(nameof(State))]
        [InverseProperty(nameof(state.customers))]
        public virtual state StateNavigation { get; set; }
        [InverseProperty(nameof(invoice.Customer))]
        public virtual ICollection<invoice> invoices { get; set; }
    }
}
