namespace NeoWharehouseUI.Models
{
    public class SupplierDto
    {
        public long Id { get; set; }
        public string? Name { get; set; }
    }

    public class CreateSupplierDto
    {
        public string Name { get; set; }
    }

    public class UpdateSupplierDto
    {
        public string Name { get; set; }
    }
}