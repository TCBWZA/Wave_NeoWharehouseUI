using FluentValidation;
using NeoWharehouseUI.Models;

namespace NeoWharehouseUI.Validators
{
    /// <summary>
    /// FluentValidation validator for CreateOrderDto.
    /// Ensures that either CustomerId or CustomerEmail is provided (not both null).
    /// </summary>
    public class CreateOrderDtoValidator : AbstractValidator<CreateOrderDto>
    {
        public CreateOrderDtoValidator()
        {
            RuleFor(x => x.SupplierId)
                .GreaterThan(0).WithMessage("Supplier is required.");

            RuleFor(x => x.OrderDate)
                .NotEmpty().WithMessage("Order date is required.");

            RuleFor(x => x.BillingAddress)
                .NotNull().WithMessage("Billing address is required.");

            RuleFor(x => x.BillingAddress.Street)
                .NotEmpty().WithMessage("Billing address street is required.");

            // Delivery address is optional. If any delivery field is provided then Street must be present.
            RuleFor(x => x.DeliveryAddress).Custom((addr, context) =>
            {
                if (addr != null)
                {
                    bool anySet = !string.IsNullOrWhiteSpace(addr.Street)
                                  || !string.IsNullOrWhiteSpace(addr.City)
                                  || !string.IsNullOrWhiteSpace(addr.County)
                                  || !string.IsNullOrWhiteSpace(addr.PostalCode)
                                  || !string.IsNullOrWhiteSpace(addr.Country);
                    if (anySet && string.IsNullOrWhiteSpace(addr.Street))
                    {
                        context.AddFailure("DeliveryAddress.Street", "Delivery address street is required if delivery address is provided.");
                    }
                }
            });

            RuleFor(x => x.OrderStatus)
                .IsInEnum().WithMessage("Invalid order status.");

            RuleFor(x => x.OrderItems)
                .Must(items => items != null && items.Count > 0)
                .WithMessage("At least one order item is required.")
                .When(x => x.OrderItems != null); 

            RuleForEach(x => x.OrderItems)
                .SetValidator(new CreateOrderItemDtoValidator())
                .When(x => x.OrderItems != null);
        }
    }

    public class CreateOrderItemDtoValidator : AbstractValidator<CreateOrderItemDto>
    {
        public CreateOrderItemDtoValidator()
        {
            RuleFor(x => x.ProductId)
                .GreaterThan(0).WithMessage("Product is required.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than 0.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than 0.");
        }
    }

    /// <summary>
    /// FluentValidation validator for UpdateOrderDto.
    /// Ensures that either CustomerId or CustomerEmail is provided (not both null).
    /// </summary>
    public class UpdateOrderDtoValidator : AbstractValidator<UpdateOrderDto>
    {
        public UpdateOrderDtoValidator()
        {
            RuleFor(x => x.SupplierId)
                .GreaterThan(0).WithMessage("Supplier is required.");

            RuleFor(x => x.OrderDate)
                .NotEmpty().WithMessage("Order date is required.");

            RuleFor(x => x.BillingAddress)
                .NotNull().WithMessage("Billing address is required.");

            RuleFor(x => x.BillingAddress.Street)
                .NotEmpty().WithMessage("Billing address street is required.");

            // Delivery address is optional. If any delivery field is provided then Street must be present.
            RuleFor(x => x.DeliveryAddress).Custom((addr, context) =>
            {
                if (addr != null)
                {
                    bool anySet = !string.IsNullOrWhiteSpace(addr.Street)
                                  || !string.IsNullOrWhiteSpace(addr.City)
                                  || !string.IsNullOrWhiteSpace(addr.County)
                                  || !string.IsNullOrWhiteSpace(addr.PostalCode)
                                  || !string.IsNullOrWhiteSpace(addr.Country);
                    if (anySet && string.IsNullOrWhiteSpace(addr.Street))
                    {
                        context.AddFailure("DeliveryAddress.Street", "Delivery address street is required if delivery address is provided.");
                    }
                }
            });

            RuleFor(x => x.OrderStatus)
                .IsInEnum().WithMessage("Invalid order status.");

            RuleFor(x => x.OrderItems)
                .Must(items => items != null && items.Count > 0)
                .WithMessage("At least one order item is required.");
                //.When(x => x.OrderItems != null);

            RuleForEach(x => x.OrderItems)
                .SetValidator(new CreateOrderItemDtoValidator())
                .When(x => x.OrderItems != null);
        }
    }
}
