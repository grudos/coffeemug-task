using FluentValidation;
using InventoryManagement.Application.Common.Exceptions;
using InventoryManagement.Application.Common.Interfaces;
using InventoryManagement.Application.Orders.Commands.CreateOrder;
using InventoryManagement.Application.Orders.Dtos;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Interfaces;
using MediatR;
using System.Text.Json.Serialization;

namespace InventoryManagement.Application.Orders.Commands.UpdateOrder;

public class UpdateOrderCommand : IRequest<OrderDto>
{
    [JsonIgnore]
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public List<OrderItemRequest> Products { get; set; } = new();
}

public class UpdateOrderCommandValidator : AbstractValidator<UpdateOrderCommand>
{
    public UpdateOrderCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id is required.");

        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("CustomerId is required.");

        RuleFor(x => x.Products)
            .NotEmpty().WithMessage("Order must contain at least one product.");

        RuleForEach(x => x.Products).ChildRules(item =>
        {
            item.RuleFor(x => x.ProductId)
                .GreaterThan(0).WithMessage("ProductId is required.");

            item.RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than zero.");
        });
    }
}

public class UpdateOrderCommandHandler : IRequestHandler<UpdateOrderCommand, OrderDto>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IDiscountService _discountService;

    public UpdateOrderCommandHandler(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        ICustomerRepository customerRepository,
        IDiscountService discountService)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _customerRepository = customerRepository;
        _discountService = discountService;
    }

    public async Task<OrderDto> Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Order), request.Id);

        var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken)
            ?? throw new NotFoundException(nameof(Customer), request.CustomerId);

        await OrderPreparation.RestoreStockAsync(_productRepository, order.Items, cancellationToken);

        var orderItems = await OrderPreparation.BuildItemsAndDeductStockAsync(
            _productRepository,
            customer,
            request.Products,
            cancellationToken);

        var discount = _discountService.Calculate(customer, orderItems);
        order.Update(customer.Id, orderItems, discount.TotalValue, discount.DiscountPercent, discount.Reason);

        await _orderRepository.SaveChangesAsync(cancellationToken);
        return OrderDto.From(order);
    }
}
