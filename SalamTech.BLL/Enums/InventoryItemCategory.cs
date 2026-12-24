using System.ComponentModel;

namespace SalamTech.BLL.Enums
{
    public enum InventoryItemCategory
    {
        [Description("Medicines")]
        Medicines = 1,

        [Description("MedicalSupplies")]
        MedicalSupplies = 2,

        [Description("Equipment")]
        Equipment = 3,

        [Description("Laboratory")]
        Laboratory = 4
    }
}
