namespace NeoWharehouseUI.Models
{
    public class ProductDto
    {
        public long Id { get; set; }
        public Guid ProductCode { get; set; }
        public string? Name { get; set; }
    }

    public class CreateProductDto
    {
        public Guid ProductCode { get; set; }
        public string Name { get; set; }
    }

    public class UpdateProductDto
    {
        public Guid ProductCode { get; set; }
        public string Name { get; set; }
    }
}