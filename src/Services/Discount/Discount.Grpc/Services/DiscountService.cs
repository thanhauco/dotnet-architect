using Discount.Grpc.Protos;
using Grpc.Core;

namespace Discount.Grpc.Services;

public class DiscountService : DiscountProtoService.DiscountProtoServiceBase
{
    private readonly ILogger<DiscountService> _logger;
    private static readonly List<CouponModel> _coupons = new();

    public DiscountService(ILogger<DiscountService> logger)
    {
        _logger = logger;
        
        // Seed some data
        if (!_coupons.Any())
        {
            _coupons.Add(new CouponModel { Id = 1, ProductName = "IPhone X", Description = "IPhone Discount", Amount = 150 });
            _coupons.Add(new CouponModel { Id = 2, ProductName = "Samsung 10", Description = "Samsung Discount", Amount = 100 });
        }
    }

    public override Task<CouponModel> GetDiscount(GetDiscountRequest request, ServerCallContext context)
    {
        var coupon = _coupons.FirstOrDefault(x => x.ProductName == request.ProductName);

        if (coupon == null)
        {
            _logger.LogInformation("Discount for ProductName={ProductName} not found.", request.ProductName);
            return Task.FromResult(new CouponModel { ProductName = "No Discount", Amount = 0, Description = "No Discount Desc" });
        }

        _logger.LogInformation("Discount retrieved for ProductName={ProductName}, Amount={Amount}", coupon.ProductName, coupon.Amount);
        return Task.FromResult(coupon);
    }

    public override Task<CouponModel> CreateDiscount(CreateDiscountRequest request, ServerCallContext context)
    {
        var coupon = request.Coupon;
        _coupons.Add(coupon);
        _logger.LogInformation("Discount is successfully created. ProductName : {ProductName}", coupon.ProductName);
        return Task.FromResult(coupon);
    }

    public override Task<CouponModel> UpdateDiscount(UpdateDiscountRequest request, ServerCallContext context)
    {
        var coupon = request.Coupon;
        var existing = _coupons.FirstOrDefault(x => x.ProductName == coupon.ProductName);
        if (existing != null)
        {
            _coupons.Remove(existing);
            _coupons.Add(coupon);
        }
        
        _logger.LogInformation("Discount is successfully updated. ProductName : {ProductName}", coupon.ProductName);
        return Task.FromResult(coupon);
    }

    public override Task<DeleteDiscountResponse> DeleteDiscount(DeleteDiscountRequest request, ServerCallContext context)
    {
        var existing = _coupons.FirstOrDefault(x => x.ProductName == request.ProductName);
        var success = false;
        if (existing != null)
        {
            _coupons.Remove(existing);
            success = true;
        }

        return Task.FromResult(new DeleteDiscountResponse { Success = success });
    }
}
