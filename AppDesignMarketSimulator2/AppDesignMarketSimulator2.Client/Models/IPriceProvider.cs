using System;

namespace AppDesignMarketSimulator2.Client.Models
{
 /// <summary>
 /// Provides the next price given the current price.
 /// </summary>
 public interface IPriceProvider
 {
 /// <summary>
 /// Computes the next price from the given current price.
 /// </summary>
 /// <param name="currentPrice">The current price.</param>
 /// <returns>The next price (never negative).</returns>
 double GetNextPrice(double currentPrice);
 }
}
