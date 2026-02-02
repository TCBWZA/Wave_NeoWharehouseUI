namespace NeoWharehouseUI.Models
{
    public class TelephoneNumberDto
    {
        public long Id { get; set; }
        public long CustomerId { get; set; }
        public string? Type { get; set; }
        public string? Number { get; set; }
    }

    public class CreateTelephoneNumberDto
    {
        public long CustomerId { get; set; }
        public string Type { get; set; }
        public string Number { get; set; }
    }

    public class UpdateTelephoneNumberDto
    {
        public string Type { get; set; }
        public string Number { get; set; }
    }
}