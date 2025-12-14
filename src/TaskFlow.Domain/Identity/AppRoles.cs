using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskFlow.Domain.Identity
{
    [Table("AppRoles")]
    public class AppRoles : IdentityRole<Guid>
    {
        public AppRoles() { }
        public Guid OrganizationId { get; set; }

        [Required]
        [MaxLength(256)]
        public required string DisplayName { get; set; }

        // Constructor để khởi tạo Role với OrganizationId
        public AppRoles(string roleName, Guid organizationId) : base(roleName)
        {
            this.OrganizationId = organizationId;
        }
    }
}
