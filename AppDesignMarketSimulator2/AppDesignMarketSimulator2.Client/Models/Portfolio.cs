using System;
using System.Collections.Generic;

namespace AppDesignMarketSimulator2.Client.Models
{
 /// <summary>
 /// Tracks a user's cash balance and owned stocks with quantities.
 /// </summary>
 public class Portfolio
 {
 private decimal _cashBalance;
 private Dictionary<Stock, int> _ownedStocks = new();

 /// <summary>
 /// Gets or sets the available cash balance in the portfolio.
 /// </summary>
 public decimal CashBalance
 {
 get => _cashBalance;
 set
 {
 if (value <0m) throw new ArgumentOutOfRangeException(nameof(value), "Cash balance cannot be negative.");
 _cashBalance = value;
 }
 }

 /// <summary>
 /// Gets or sets the dictionary of owned stocks and their quantities.
 /// </summary>
 public Dictionary<Stock, int> OwnedStocks
 {
 get => _ownedStocks;
 set => _ownedStocks = value ?? throw new ArgumentNullException(nameof(value));
 }
 }
}
