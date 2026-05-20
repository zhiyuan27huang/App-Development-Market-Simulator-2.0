using System;

namespace AppDesignMarketSimulator2.Client.Models
{
 /// <summary>
 /// Represents a tradable asset.
 /// </summary>
 public class Stock
 {
 private string _symbol = string.Empty;
 private decimal _currentPrice;

 /// <summary>
 /// Gets or sets the ticker symbol of the stock.
 /// </summary>
 public string Symbol
 {
 get => _symbol;
 set => _symbol = value ?? throw new ArgumentNullException(nameof(value));
 }

 /// <summary>
 /// Gets or sets the current price of the stock.
 /// </summary>
 public decimal CurrentPrice
 {
 get => _currentPrice;
 set
 {
 if (value <0m) throw new ArgumentOutOfRangeException(nameof(value), "Price cannot be negative.");
 _currentPrice = value;
 }
 }
 }
}
