using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Performance_Management.Models
{
    public partial class Role
    {
        public Role()
        {
            Pers = new HashSet<Permission>();
            Users = new HashSet<User>(); // Add this line
        }

        [Key]
        [Column("ROLE_ID")]
        public int RoleId { get; set; }

        [Column("ROLE_NAME")]
        [StringLength(100)]
        public string RoleName { get; set; }

        // Add this navigation property
        public virtual ICollection<User> Users { get; set; }

        // Existing navigation property
        public virtual ICollection<Permission> Pers { get; set; }
    }
}