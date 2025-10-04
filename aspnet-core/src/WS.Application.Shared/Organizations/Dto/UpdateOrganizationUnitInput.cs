using System.ComponentModel.DataAnnotations;
using Abp.Organizations;

namespace WS.Organizations.Dto
{
    public class UpdateOrganizationUnitInput
    {
        [Range(1, long.MaxValue)]
        public long Id { get; set; }

        [Required]
        [StringLength(OrganizationUnit.MaxDisplayNameLength)]
        public string DisplayName { get; set; }
        public string UnitCode { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
    }
}