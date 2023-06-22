using Nexus.Common.Domain;

namespace Ordering.API.Domain.AggregatesModel.OrderAggregate;

public class OrderItem : Entity
{
    private string _productName;
    private string _pictureUrl;
    private decimal _unitPrice;
    private decimal _discount;
    private int _units;

    public int ProductId { get; private set; }
    public decimal UnitPrice => _unitPrice;
    public decimal Discount => _discount;
    public int Units => _units;

    protected OrderItem() { }

    public OrderItem(int productId, string productName, decimal unitPrice, decimal discount, string pictureUrl, int units = 1)
    {
        if (units <= 0)
        {
            throw new Exception("Invalid number of units");
        }

        if ((unitPrice * units) < discount)
        {
            throw new Exception("The total of order item is lower than applied discount");
        }

        ProductId = productId;
        _productName = productName;
        _unitPrice = unitPrice;
        _discount = discount;
        _units = units;
        _pictureUrl = pictureUrl;
    }

    public void SetNewDiscount(decimal discount)
    {
        if (discount < 0)
        {
            throw new Exception("Discount is invalid");
        }

        _discount = discount;
    }

    public void AddUnits(int units)
    {
        if (units < 0)
        {
            throw new Exception("Invalid units");
        }

        _units += units;
    }
}
