using System;
using System.Collections.Generic;
using AppDesignMarketSimulator2.Client;

namespace AppDesignMarketSimulator2.Client.Models
{
 /// <summary>
 /// Random strategy: randomly buy, sell or do nothing.
 /// </summary>
 public class RandomStrategy : ITradingStrategy
 {
 private readonly Random _rnd;
 private readonly int _quantity;

 public RandomStrategy() : this(seed: Environment.TickCount, quantity:1)
 {
 }
 public RandomStrategy(int seed =123, int quantity =1)
 {
 _rnd = new Random(seed);
 _quantity = quantity;
 }

 public Order? Decide(Stock stock, Portfolio portfolio, List<double> priceHistory)
 {
 var r = _rnd.NextDouble();
 if (r <0.4) return null; //40% do nothing
 if (r <0.7) return new Order { OrderType = OrderType.Market, Side = OrderSide.Buy, Quantity = _quantity, Timestamp = DateTime.UtcNow };
 return new Order { OrderType = OrderType.Market, Side = OrderSide.Sell, Quantity = _quantity, Timestamp = DateTime.UtcNow };
 }
 }
}
