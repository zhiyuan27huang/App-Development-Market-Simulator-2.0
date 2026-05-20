using System;
using System.Collections.Generic;
using System.Linq;
using AppDesignMarketSimulator2.Client;

namespace AppDesignMarketSimulator2.Client.Models
{
 /// <summary>
 /// Mean reversion: buy when price deviates below moving average by threshold, sell when above.
 /// </summary>
 public class MeanReversionStrategy : ITradingStrategy
 {
 private readonly int _lookback;
 private readonly double _threshold; // fraction, e.g.,0.02 =2%
 private readonly int _quantity;

 public MeanReversionStrategy() : this(lookback:20, threshold:0.02, quantity:1)
 {
 }

 public MeanReversionStrategy(int lookback =20, double threshold =0.02, int quantity =1)
 {
 if (lookback <=0) throw new ArgumentOutOfRangeException(nameof(lookback));
 if (threshold <=0) throw new ArgumentOutOfRangeException(nameof(threshold));
 if (quantity <=0) throw new ArgumentOutOfRangeException(nameof(quantity));
 _lookback = lookback;
 _threshold = threshold;
 _quantity = quantity;
 }

 public Order? Decide(Stock stock, Portfolio portfolio, List<double> priceHistory)
 {
 if (stock is null) throw new ArgumentNullException(nameof(stock));
 if (portfolio is null) throw new ArgumentNullException(nameof(portfolio));
 if (priceHistory is null) throw new ArgumentNullException(nameof(priceHistory));

 if (priceHistory.Count < _lookback) return null;
 var window = priceHistory.Skip(Math.Max(0, priceHistory.Count - _lookback)).Take(_lookback).ToList();
 var avg = window.Average();
 var last = priceHistory.Last();
 var diff = (last - avg) / avg;

 if (diff <= -_threshold)
 {
 // price significantly below mean -> buy
 return new Order { OrderType = OrderType.Market, Side = OrderSide.Buy, Quantity = _quantity, Timestamp = DateTime.UtcNow };
 }

 if (diff >= _threshold)
 {
 // price significantly above mean -> sell
 return new Order { OrderType = OrderType.Market, Side = OrderSide.Sell, Quantity = _quantity, Timestamp = DateTime.UtcNow };
 }

 return null;
 }
 }
}
