using FluentValidation;
using InventoryManagement.Application.Common.Exceptions;
using InventoryManagement.Application.Common.Interfaces;
using InventoryManagement.Application.Orders.Commands;
using InventoryManagement.Application.Orders.Dtos;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Interfaces;
using MediatR;

namespace InventoryManagement.Application.Orders.Commands.CreateOrder;

public record OrderItemRequest(int ProductId, int Quantity);

public record CreateOrderCommand(
    int CustomerId,
    List<OrderItemRequest> Products) : IRequest<CreateOrderResult>;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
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

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, CreateOrderResult>
{
    private readonly IProductRepository _productRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IDiscountService _discountService;

    public CreateOrderCommandHandler(
        IProductRepository productRepository,
        IOrderRepository orderRepository,
        ICustomerRepository customerRepository,
        IDiscountService discountService)
    {
        _productRepository = productRepository;
        _orderRepository = orderRepository;
        _customerRepository = customerRepository;
        _discountService = discountService;
    }

    public async Task<CreateOrderResult> Handle(
        CreateOrderCommand request,
        CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken)
            ?? throw new NotFoundException(nameof(Customer), request.CustomerId);

        var orderItems = await OrderPreparation.BuildItemsAndDeductStockAsync(
            _productRepository,
            customer,
            request.Products,
            cancellationToken);

        var discount = _discountService.Calculate(customer, orderItems);

        var order = Order.Create(
            customer.Id,
            orderItems,
            discount.TotalValue,
            discount.DiscountPercent,
            discount.Reason);

        await _orderRepository.AddAsync(order, cancellationToken);
        await _orderRepository.SaveChangesAsync(cancellationToken);

        return new CreateOrderResult(
            order.Id,
            order.TotalValue,
            order.DiscountPercent,
            order.DiscountReason);
    }
}
