using Abp.Organizations;

namespace WS.OrganizationUnits
{
    public class OrganizationUnitExtended : OrganizationUnit
    {
        public virtual string UnitCode { get; set; }
        public virtual string Phone { get; set; }
        public virtual string Address { get; set; }


    }
}
