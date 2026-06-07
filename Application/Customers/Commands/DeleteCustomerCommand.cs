using InventoryManagement.Application.Common.Exceptions;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Interfaces;
using MediatR;

namespace InventoryManagement.Application.Customers.Commands.DeleteCustomer;

public record DeleteCustomerCommand(int Id) : IRequest;

public class DeleteCustomerCommandHandler : IRequestHandler<DeleteCustomerCommand>
{
    private readonly ICustomerRepository _customerRepository;

    public DeleteCustomerCommandHandler(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Customer), request.Id);

        if (await _customerRepository.HasOrdersAsync(request.Id, cancellationToken))
            throw new ConflictException($"Customer with id '{request.Id}' cannot be deleted because they have existing orders.");

        _customerRepository.Delete(customer);
        await _customerRepository.SaveChangesAsync(cancellationToken);
    }
}
