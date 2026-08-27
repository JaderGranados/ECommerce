using ECommerce.Domain.Common;
using ECommerce.Domain.Orders.Events;
using ECommerce.Domain.Orders.Exceptions;

namespace ECommerce.Domain.Orders;

public sealed class Order : AggregateRoot<OrderId>
{
    private readonly List<OrderItem> _items = [];

    public Guid CustomerId { get; private set; }

    public OrderStatus Status { get; private set; }

    public IReadOnlyCollection<OrderItem> Items
        => _items.AsReadOnly();

    public string Currency { get; private set; }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private Order()
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    {
        // Required by EF Core
    }

    private Order(
        OrderId id,
        Guid customerId,
        string currency)
    : base(id)
    {
        CustomerId = customerId;
        Currency = currency;
        Status = OrderStatus.Draft;
    }

    public Money SubTotal
    {
        get
        {
            if (_items.Count == 0)
                return Money.Create(0, Currency);

            return _items
                .Select(x => x.Total)
                .Aggregate((current, next) =>
                    current.Add(next));
        }
    }

    public Address? ShippingAddress { get; private set; }

    public static Order Create(
        Guid customerId,
        string currency)
    {
        if (customerId == Guid.Empty)
            throw new ArgumentException(
                "Customer ID cannot be empty.",
                nameof(customerId));

        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException(
                "Currency is required.",
                nameof(currency));

        return new Order(
            OrderId.Create(),
            customerId,
            currency.ToUpperInvariant());
    }

    public void AddItem(
        Guid productId,
        string productName,
        decimal unitPrice,
        int quantity)
    {
        EnsureDraft();

        var existingItem = _items
            .FirstOrDefault(x => x.ProductId == productId);

        if (existingItem is not null)
        {
            if (quantity <= 0)
            {
                _items.Remove(existingItem);
                return;
            }
            existingItem.ChangeQuantity(quantity);

            return;
        }

        var item = OrderItem.Create(
            productId,
            productName,
            Money.Create(unitPrice, Currency),
            quantity);

        _items.Add(item);
    }

    public void RemoveItem(Guid productId)
    {
        EnsureDraft();

        var item = _items
            .FirstOrDefault(x => x.ProductId == productId);

        if (item is null)
            return;

        _items.Remove(item);
    }

    public void ChangeItemQuantity(
        Guid productId,
        int quantity)
    {
        EnsureDraft();

        var item = _items
            .FirstOrDefault(x => x.ProductId == productId) ?? throw new InvalidOperationException(
                "The product does not exist in this order.");
        item.ChangeQuantity(quantity);
    }

    public void Submit()
    {
        EnsureDraft();

        if (_items.Count == 0)
        {
            throw new SubmitEmptyOrderException(Id);
        }

        if (ShippingAddress is null)
        {
            throw new SubmitOrderWithoutShippingAddressException(Id);
        }

        Status = OrderStatus.PendingPayment;
        AddDomainEvent(new OrderSubmittedDomainEvent(
            Id,
            CustomerId,
            SubTotal));
    }

    public void Cancel()
    {
        if (Status is OrderStatus.Paid
            or OrderStatus.Preparing
            or OrderStatus.Shipped
            or OrderStatus.Delivered)
        {
            throw new OrderCannotBeCancelException(Id, Status);
        }

        Status = OrderStatus.Cancelled;
    }

    public void Pay()
    {
        if (Status != OrderStatus.PendingPayment)
        {
            throw new OrderCannotBePaidException(Id, Status);
        }

        Status = OrderStatus.Paid;

        AddDomainEvent(
            new OrderPaidDomainEvent(Id));
    }

    public void Ship()
    {
        if (Status != OrderStatus.Paid)
        {
            throw new OrderCannotBeShippedException(
                Id);
        }

        Status = OrderStatus.Shipped;

        AddDomainEvent(
            new OrderShippedDomainEvent(Id));
    }

    public void SetShippingAddress(Address address)
    {
        if (Status != OrderStatus.Draft)
        {
            throw new ShippingAddressCannotBeChangedException(
                Id,
                Status);
        }

        ShippingAddress = address;
    }

    private void EnsureDraft()
    {
        if (Status != OrderStatus.Draft)
        {
            throw new OrderMustBeInDraftStatusException(Id, Status);
        }
    }
}