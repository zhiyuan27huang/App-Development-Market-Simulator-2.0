using System;

namespace AppDesignMarketSimulator2.Client.Models
{
 /// <summary>
 /// Represents a trade order.
 /// </summary>
 public class Order
 {
 private OrderType _orderType;
 private OrderSide _side;
 private int _quantity;
 private decimal? _targetPrice;
 private DateTime _timestamp;

 /// <summary>
 /// Gets or sets the type of the order (Market or Limit).
 /// </summary>
 public OrderType OrderType
 {
 get => _orderType;
 set => _orderType = value;
 }

 /// <summary>
 /// Gets or sets whether the order is a buy or sell.
 /// </summary>
 public OrderSide Side
 {
 get => _side;
 set => _side = value;
 }

 /// <summary>
 /// Gets or sets the quantity of shares for the order.
 /// </summary>
 public int Quantity
 {
 get => _quantity;
 set
 {
 if (value <=0) throw new ArgumentOutOfRangeException(nameof(value), "Quantity must be positive.");
 _quantity = value;
 }
 }

 /// <summary>
 /// Gets or sets the target price for limit orders. Null for market orders.
 /// </summary>
 public decimal? TargetPrice
 {
 get => _targetPrice;
 set
 {
 if (value.HasValue && value.Value <0m) throw new ArgumentOutOfRangeException(nameof(value), "Target price cannot be negative.");
 _targetPrice = value;
 }
 }

 /// <summary>
 /// Gets or sets the timestamp when the order was created.
 /// </summary>
 public DateTime Timestamp
 {
 get => _timestamp;
 set => _timestamp = value;
 }
 }
}
