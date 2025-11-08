using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace MMABooksEFClasses.Models
{
    public partial class state
    {
        public state()
        {
            customers = new HashSet<customer>();
        }

        [Key]
        [StringLength(2)]
        public string StateCode { get; set; }
        [Required]
        [StringLength(20)]
        public string StateName { get; set; }

        [InverseProperty(nameof(customer.StateNavigation))]
        public virtual ICollection<customer> customers { get; set; }
    }
}
