namespace NeoWharehouseUI.Models
{
    public class CustomerDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public List<TelephoneNumberDto>? PhoneNumbers { get; set; }
    }

    public class CreateCustomerDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public List<CreateTelephoneNumberForCustomerDto>? PhoneNumbers { get; set; }
    }

    public class UpdateCustomerDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
    }

    public class CreateTelephoneNumberForCustomerDto
    {
        public string? Type { get; set; }
        public string? Number { get; set; }
    }
}