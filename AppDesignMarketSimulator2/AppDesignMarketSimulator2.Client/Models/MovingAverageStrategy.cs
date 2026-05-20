using System;
using System.Collections.Generic;
using System.Linq;
using AppDesignMarketSimulator2.Client;

namespace AppDesignMarketSimulator2.Client.Models
{
 /// <summary>
 /// Simple moving-average crossover strategy.
 /// Buys when short-term average crosses above long-term average, sells when it crosses below.
 /// </summary>
 public class MovingAverageStrategy : ITradingStrategy
 {
 private readonly int _shortPeriod;
 private readonly int _longPeriod;
 private readonly int _quantity;

 public MovingAverageStrategy() : this(shortPeriod:3, longPeriod:10, quantity:1)
 {
 }

 public MovingAverageStrategy(int shortPeriod =3, int longPeriod =10, int quantity =1)
 {
 if (shortPeriod <=0) throw new ArgumentOutOfRangeException(nameof(shortPeriod));
 if (longPeriod <=0) throw new ArgumentOutOfRangeException(nameof(longPeriod));
 if (shortPeriod >= longPeriod) throw new ArgumentException("shortPeriod must be less than longPeriod");
 if (quantity <=0) throw new ArgumentOutOfRangeException(nameof(quantity));

 _shortPeriod = shortPeriod;
 _longPeriod = longPeriod;
 _quantity = quantity;
 }

 public Order? Decide(Stock stock, Portfolio portfolio, List<double> priceHistory)
 {
 if (stock is null) throw new ArgumentNullException(nameof(stock));
 if (portfolio is null) throw new ArgumentNullException(nameof(portfolio));
 if (priceHistory is null) throw new ArgumentNullException(nameof(priceHistory));

 if (priceHistory.Count < _longPeriod)
 return null;

 double ShortAvg(IEnumerable<double> seq) => seq.Average();

 var lastPrices = priceHistory;
 var shortWindow = lastPrices.Skip(Math.Max(0, lastPrices.Count - _shortPeriod)).Take(_shortPeriod);
 var longWindow = lastPrices.Skip(Math.Max(0, lastPrices.Count - _longPeriod)).Take(_longPeriod);

 double shortAvg = ShortAvg(shortWindow);
 double longAvg = ShortAvg(longWindow);

 if (shortAvg > longAvg)
 {
 return new Order
 {
 OrderType = OrderType.Market,
 Side = OrderSide.Buy,
 Quantity = _quantity,
 TargetPrice = null,
 Timestamp = DateTime.UtcNow
 };
 }

 if (shortAvg < longAvg)
 {
 return new Order
 {
 OrderType = OrderType.Market,
 Side = OrderSide.Sell,
 Quantity = _quantity,
 TargetPrice = null,
 Timestamp = DateTime.UtcNow
 };
 }

 return null;
 }
 }
}
