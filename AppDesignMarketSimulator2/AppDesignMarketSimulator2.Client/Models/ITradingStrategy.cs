using System;
using System.Collections.Generic;

namespace AppDesignMarketSimulator2.Client.Models
{
 /// <summary>
 /// Contract for trading strategies assignable to a trader.
 /// </summary>
 public interface ITradingStrategy
 {
 /// <summary>
 /// Decide whether to place an order based on the provided stock, portfolio, and recent price history.
 /// Implementations must not modify the provided portfolio directly; they should only return an
 /// <see cref="Order"/> describing the desired action, or null if no action should be taken.
 /// </summary>
 /// <param name="stock">The stock under consideration.</param>
 /// <param name="portfolio">The trader's current portfolio (read-only for strategies).</param>
 /// <param name="priceHistory">A chronological list of recent prices (oldest first, latest last).</param>
 /// <returns>An <see cref="Order"/> describing the intended trade, or null to take no action.</returns>
 Order? Decide(Stock stock, Portfolio portfolio, List<double> priceHistory);
 }
}
