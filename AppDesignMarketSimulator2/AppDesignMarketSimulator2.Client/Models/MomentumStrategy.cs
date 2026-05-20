using System;
using System.Collections.Generic;
using AppDesignMarketSimulator2.Client;

namespace AppDesignMarketSimulator2.Client.Models
{
 /// <summary>
 /// Momentum strategy: Buy if price rose for3 consecutive ticks, Sell if dropped for3 consecutive ticks.
 /// Strategy does not modify the portfolio directly; it only returns an Order or null.
 /// </summary>
 public class MomentumStrategy : ITradingStrategy
 {
 private readonly int _consecutiveTicks;
 private readonly int _defaultQuantity;

 /// <summary>
 /// Parameterless constructor for frameworks that require dynamic instantiation.
 /// Delegates to the main constructor with sensible defaults.
 /// </summary>
 public MomentumStrategy() : this(consecutiveTicks:3, defaultQuantity:1)
 {
 }

 /// <summary>
 /// Initializes a new instance of <see cref="MomentumStrategy"/>.
 /// </summary>
 /// <param name="consecutiveTicks">Number of consecutive ticks to consider (default3).</param>
 /// <param name="defaultQuantity">Quantity to trade when signalling (default1).</param>
 public MomentumStrategy(int consecutiveTicks =3, int defaultQuantity =1)
 {
 if (consecutiveTicks <=0) throw new ArgumentOutOfRangeException(nameof(consecutiveTicks));
 if (defaultQuantity <=0) throw new ArgumentOutOfRangeException(nameof(defaultQuantity));
 _consecutiveTicks = consecutiveTicks;
 _defaultQuantity = defaultQuantity;
 }

 /// <summary>
 /// Decide whether to place a buy/sell order based on momentum.
 /// </summary>
 /// <param name="stock">The stock under consideration.</param>
 /// <param name="portfolio">The trader's portfolio (read-only).</param>
 /// <param name="priceHistory">Chronological list of past prices (oldest first).</param>
 /// <returns>An Order to execute, or null for no action.</returns>
 public Order? Decide(Stock stock, Portfolio portfolio, List<double> priceHistory)
 {
 if (stock is null) throw new ArgumentNullException(nameof(stock));
 if (portfolio is null) throw new ArgumentNullException(nameof(portfolio));
 if (priceHistory is null) throw new ArgumentNullException(nameof(priceHistory));

 if (priceHistory.Count < _consecutiveTicks +1)
 {
 // Need at least consecutiveTicks+1 prices to detect consecutive changes
 return null;
 }

 // Check last N changes
 int startIndex = priceHistory.Count - _consecutiveTicks -1; // index of price before first change
 bool allUp = true;
 bool allDown = true;
 for (int i = startIndex +1; i < priceHistory.Count; i++)
 {
 double prev = priceHistory[i -1];
 double curr = priceHistory[i];
 if (curr <= prev) allUp = false;
 if (curr >= prev) allDown = false;
 }

 if (allUp)
 {
 // Signal Buy (market order)
 return new Order
 {
 OrderType = OrderType.Market,
 Side = OrderSide.Buy,
 Quantity = _defaultQuantity,
 TargetPrice = null,
 Timestamp = DateTime.UtcNow
 };
 }

 if (allDown)
 {
 // Signal Sell (market order)
 return new Order
 {
 OrderType = OrderType.Market,
 Side = OrderSide.Sell,
 Quantity = _defaultQuantity,
 TargetPrice = null,
 Timestamp = DateTime.UtcNow
 };
 }

 return null;
 }
 }
}
