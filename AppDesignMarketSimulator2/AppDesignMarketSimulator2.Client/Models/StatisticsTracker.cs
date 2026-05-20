using System;
using System.Collections.Generic;
using System.Linq;

namespace AppDesignMarketSimulator2.Client.Models
{
 /// <summary>
 /// Tracks trading statistics by subscribing to a <see cref="_engine"/>.
 /// Tracks per-trader profit/loss, total trades executed, and maximum drawdown.
 /// </summary>
 public class StatisticsTracker : IDisposable
 {
 private readonly MarketEngine _engine;

 // Baseline (initial) portfolio value per trader used to compute P/L
 private readonly Dictionary<Trader, decimal> _initialValue = new();

 // Latest computed profit/loss per trader
 private readonly Dictionary<Trader, decimal> _profitLoss = new();

 // Peak portfolio value observed per trader (for drawdown computation)
 private readonly Dictionary<Trader, decimal> _peakValue = new();

 // Maximum drawdown observed per trader (peak - trough)
 private readonly Dictionary<Trader, decimal> _maxDrawdown = new();

 /// <summary>
 /// Total number of trades executed since tracker creation or last reset.
 /// </summary>
 public int TotalTradesExecuted { get; private set; }

 /// <summary>
 /// Read-only snapshot of current profit/loss per trader.
 /// </summary>
 public IReadOnlyDictionary<Trader, decimal> ProfitLoss => _profitLoss;

 /// <summary>
 /// Read-only snapshot of maximum drawdown per trader.
 /// </summary>
 public IReadOnlyDictionary<Trader, decimal> MaxDrawdown => _maxDrawdown;

 /// <summary>
 /// Initializes a new instance of <see cref="StatisticsTracker"/> and subscribes to the provided <see cref="_engine"/> events.
 /// </summary>
 /// <param name="engine">Market engine to observe.</param>
 public StatisticsTracker(MarketEngine engine)
 {
 _engine = engine ?? throw new ArgumentNullException(nameof(engine));

 // Initialize trackers for existing traders
 foreach (var trader in _engine.Traders)
 {
 decimal val = ComputePortfolioValue(trader);
 _initialValue[trader] = val;
 _profitLoss[trader] =0m;
 _peakValue[trader] = val;
 _maxDrawdown[trader] =0m;
 }

 _engine.TradeExecuted += OnTradeExecuted;
 }

 private void EnsureTraderInitialized(Trader trader)
 {
 if (!_initialValue.ContainsKey(trader))
 {
 decimal val = ComputePortfolioValue(trader);
 _initialValue[trader] = val;
 _profitLoss[trader] =0m;
 _peakValue[trader] = val;
 _maxDrawdown[trader] =0m;
 }
 }

 private void OnTradeExecuted(object? sender, TradeExecutedEventArgs e)
 {
 if (e == null) return;

 var trader = e.Trader ?? throw new ArgumentNullException(nameof(e.Trader));

 // Ensure we have baseline info for this trader
 EnsureTraderInitialized(trader);

 // Update total trades counter
 TotalTradesExecuted++;

 // Recalculate current portfolio value
 decimal currentValue = ComputePortfolioValue(trader);

 // Update P/L: current - initial
 decimal initial = _initialValue[trader];
 decimal pnl = currentValue - initial;
 _profitLoss[trader] = pnl;

 // Update peak and drawdown
 if (currentValue > _peakValue[trader])
 {
 _peakValue[trader] = currentValue;
 }
 else
 {
 decimal drawdown = _peakValue[trader] - currentValue;
 if (drawdown > _maxDrawdown[trader])
 {
 _maxDrawdown[trader] = drawdown;
 }
 }
 }

 /// <summary>
 /// Computes the total portfolio value (cash + market value of holdings) for the given trader.
 /// </summary>
 /// <param name="trader">Trader whose portfolio to value.</param>
 /// <returns>Total portfolio value as decimal.</returns>
 private decimal ComputePortfolioValue(Trader trader)
 {
 if (trader == null) throw new ArgumentNullException(nameof(trader));

 decimal total = trader.Portfolio?.CashBalance ??0m;

 if (trader.Portfolio?.OwnedStocks != null)
 {
 foreach (var kvp in trader.Portfolio.OwnedStocks)
 {
 var stock = kvp.Key;
 int qty = kvp.Value;
 if (stock != null && qty >0)
 {
 total += stock.CurrentPrice * qty;
 }
 }
 }

 return total;
 }

 /// <summary>
 /// Reset tracked statistics. Initializes baselines from current portfolio values.
 /// </summary>
 public void Reset()
 {
 _initialValue.Clear();
 _profitLoss.Clear();
 _peakValue.Clear();
 _maxDrawdown.Clear();
 TotalTradesExecuted =0;

 foreach (var trader in _engine.Traders)
 {
 decimal val = ComputePortfolioValue(trader);
 _initialValue[trader] = val;
 _profitLoss[trader] =0m;
 _peakValue[trader] = val;
 _maxDrawdown[trader] =0m;
 }
 }

 /// <summary>
 /// Unsubscribe from market events and free resources.
 /// </summary>
 public void Dispose()
 {
 _engine.TradeExecuted -= OnTradeExecuted;
 }
 }
}
