using System;

namespace AppDesignMarketSimulator2.Client.Models
{
 /// <summary>
 /// Random walk price provider using a simple random walk with drift (geometric-style update).
 /// Deterministic when a seed is provided.
 /// </summary>
 public class RandomWalkProvider : IPriceProvider
 {
 private readonly Random _rnd;
 private readonly double _drift;
 private readonly double _volatility;

 /// <summary>
 /// Initializes a new instance of <see cref="RandomWalkProvider"/>.
 /// </summary>
 /// <param name="seed">Seed for the pseudo-random number generator to ensure determinism.</param>
 /// <param name="drift">The expected drift (per-step) applied to log-returns. Default is0.0.</param>
 /// <param name="volatility">The volatility (standard deviation) applied to random shocks. Default is0.01.</param>
 public RandomWalkProvider(int seed, double drift =0.0, double volatility =0.01)
 {
 _rnd = new Random(seed);
 _drift = drift;
 _volatility = volatility;
 }

 /// <summary>
 /// Computes the next price using a geometric random walk with drift:
 /// newPrice = currentPrice * exp(drift + volatility * Normal(0,1)).
 /// Ensures the returned price is never negative.
 /// </summary>
 /// <param name="currentPrice">The current price (must be >=0).</param>
 /// <returns>The next price (never negative).</returns>
 public double GetNextPrice(double currentPrice)
 {
 if (double.IsNaN(currentPrice) || double.IsInfinity(currentPrice))
 throw new ArgumentException("currentPrice must be a finite number", nameof(currentPrice));

 if (currentPrice <0.0)
 throw new ArgumentOutOfRangeException(nameof(currentPrice), "currentPrice cannot be negative");

 // Generate a standard normal using Box-Muller transform
 double u1 =1.0 - _rnd.NextDouble(); // avoid zero
 double u2 =1.0 - _rnd.NextDouble();
 double standardNormal = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);

 double logReturn = _drift + _volatility * standardNormal;
 double nextPrice = currentPrice * Math.Exp(logReturn);

 // Ensure non-negative (numerical safety)
 if (double.IsNaN(nextPrice) || double.IsInfinity(nextPrice))
 nextPrice =0.0;

 return Math.Max(0.0, nextPrice);
 }
 }
}
