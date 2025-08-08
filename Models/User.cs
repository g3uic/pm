using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Performance_Management.Models
{
    public partial class User
    {
        public User()
        {
            Departments = new HashSet<Department>();
            DeputyOffices = new HashSet<DeputyOffice>();
            Evidences = new HashSet<Evidence>();
            GeneralDirectorates = new HashSet<GeneralDirectorate>();
        }

        [Key]
        [Column("USER_ID")]
        public int UserId { get; set; }

        [Column("USER_FIRST_NAME")]
        [StringLength(100)]
        public string UserFirstName { get; set; }

        [Column("USER_LAST_NAME")]
        [StringLength(100)]
        public string UserLastName { get; set; }

        [Column("USER_EMAIL")]
        [StringLength(150)]
        public string UserEmail { get; set; }

        [Column("USER_OFFICE_PHONE")]
        [StringLength(20)]
        public string UserOfficePhone { get; set; }

        [Column("USER_PASSWORD")]
        [StringLength(255)]
        public string UserPassword { get; set; }

        [Column("USER_LAST_LOGIN_DATE")]
        public DateTime? UserLastLoginDate { get; set; }

        [Column("ROLE_ID")]
        public int? RoleId { get; set; }

        // Add this navigation property
        public virtual Role Role { get; set; }

        // Existing navigation properties
        public virtual ICollection<Department> Departments { get; set; }
        public virtual ICollection<DeputyOffice> DeputyOffices { get; set; }
        public virtual ICollection<Evidence> Evidences { get; set; }
        public virtual ICollection<GeneralDirectorate> GeneralDirectorates { get; set; }
        public object GeneralDirectorate { get; internal set; }
    }
}