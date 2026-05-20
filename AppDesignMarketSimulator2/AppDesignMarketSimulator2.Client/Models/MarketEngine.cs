using System;
using System.Collections.Generic;
using System.Linq;
using AppDesignMarketSimulator2.Client; // import enums OrderType, OrderSide

namespace AppDesignMarketSimulator2.Client.Models
{
 /// <summary>
 /// Event arguments for executed trades.
 /// </summary>
 public class TradeExecutedEventArgs : EventArgs
 {
 /// <summary>
 /// The trader who executed the trade.
 /// </summary>
 public Trader Trader { get; init; }

 /// <summary>
 /// The stock that was traded.
 /// </summary>
 public Stock Stock { get; init; }

 /// <summary>
 /// The order that was executed.
 /// </summary>
 public Order Order { get; init; }

 /// <summary>
 /// The price at which the trade was executed.
 /// </summary>
 public decimal ExecutedPrice { get; init; }

 /// <summary>
 /// Quantity that was executed.
 /// </summary>
 public int Quantity { get; init; }

 /// <summary>
 /// Timestamp of execution.
 /// </summary>
 public DateTime Timestamp { get; init; }

 public TradeExecutedEventArgs(Trader trader, Stock stock, Order order, decimal executedPrice, int quantity, DateTime timestamp)
 {
 Trader = trader ?? throw new ArgumentNullException(nameof(trader));
 Stock = stock ?? throw new ArgumentNullException(nameof(stock));
 Order = order ?? throw new ArgumentNullException(nameof(order));
 ExecutedPrice = executedPrice;
 Quantity = quantity;
 Timestamp = timestamp;
 }
 }

 /// <summary>
 /// Simulates a market: maintains traders, stocks, price providers and executes orders per tick.
 /// </summary>
 public class MarketEngine
 {
 private readonly Dictionary<Stock, IPriceProvider> _priceProviders = new();
 private readonly Dictionary<Stock, List<double>> _priceHistories = new();

 /// <summary>
 /// Traders participating in the simulation.
 /// </summary>
 public List<Trader> Traders { get; } = new();

 /// <summary>
 /// Stocks traded in the simulation.
 /// </summary>
 public List<Stock> Stocks { get; } = new();

 /// <summary>
 /// Raised when a trade is executed.
 /// </summary>
 public event EventHandler<TradeExecutedEventArgs>? TradeExecuted;

 /// <summary>
 /// Raised when a trader's balance updates (after trade execution) so UI can update per-trader charts.
 /// </summary>
 public event EventHandler<(Trader trader, decimal newBalance)>? BalanceUpdated;

 /// <summary>
 /// Per-trader balance history (ticks -> balance) useful for per-trader charts. Keys are traders; values are chronological balances.
 /// </summary>
 public Dictionary<Trader, List<decimal>> TraderBalanceHistory { get; } = new();

 /// <summary>
 /// Adds a stock to the market with the associated price provider.
 /// </summary>
 /// <param name="stock">Stock instance to add.</param>
 /// <param name="provider">Price provider for generating prices for this stock.</param>
 public void AddStock(Stock stock, IPriceProvider provider)
 {
 if (stock == null) throw new ArgumentNullException(nameof(stock));
 if (provider == null) throw new ArgumentNullException(nameof(provider));
 if (Stocks.Contains(stock)) throw new InvalidOperationException("Stock already added.");

 Stocks.Add(stock);
 _priceProviders[stock] = provider;
 _priceHistories[stock] = new List<double> { (double)stock.CurrentPrice };
 }

 /// <summary>
 /// Adds a trader to the market.
 /// </summary>
 /// <param name="trader">Trader to add.</param>
 public void AddTrader(Trader trader)
 {
 if (trader == null) throw new ArgumentNullException(nameof(trader));
 if (Traders.Contains(trader)) throw new InvalidOperationException("Trader already added.");
 Traders.Add(trader);
 TraderBalanceHistory[trader] = new List<decimal> { trader.Portfolio.CashBalance };
 }

 /// <summary>
 /// Gets the price history for a given stock. The returned list is the internal history and should be treated as read-only by callers.
 /// </summary>
 /// <param name="stock">Stock to retrieve history for.</param>
 /// <returns>List of historical prices (oldest first).</returns>
 public IReadOnlyList<double> GetPriceHistory(Stock stock)
 {
 if (stock == null) throw new ArgumentNullException(nameof(stock));
 if (!_priceHistories.TryGetValue(stock, out var history)) throw new KeyNotFoundException("Stock not registered in market engine.");
 return history.AsReadOnly();
 }

 /// <summary>
 /// Advances the simulation by one tick: updates prices, asks strategies for orders and executes valid trades.
 /// </summary>
 public void ProcessTick()
 {
 //1. Update prices for each stock
 foreach (var stock in Stocks.ToList())
 {
 if (!_priceProviders.TryGetValue(stock, out var provider))
 continue; // no provider, skip

 double current = (double)stock.CurrentPrice;
 double next = provider.GetNextPrice(current);

 // update stock price
 stock.CurrentPrice = Convert.ToDecimal(next);

 // append to history
 if (_priceHistories.TryGetValue(stock, out var history))
 {
 history.Add(next);
 }
 else
 {
 _priceHistories[stock] = new List<double> { next };
 }
 }

 //2. For each trader, for each stock ask strategy and attempt to execute
 foreach (var trader in Traders.ToList())
 {
 var strategy = trader.Strategy;
 if (strategy == null)
 continue;

 foreach (var stock in Stocks.ToList())
 {
 // provide a copy of history reference (strategy must not modify portfolio; history can be read-only)
 if (!_priceHistories.TryGetValue(stock, out var history))
 continue;

 Order? order = null;
 try
 {
 // Pass a shallow copy of history to avoid strategy mutating internal list
 order = strategy.Decide(stock, trader.Portfolio, new List<double>(history));
 }
 catch
 {
 // swallow strategy exceptions to keep simulation running
 continue;
 }

 if (order == null)
 continue;

 // Determine execution price and whether order can be executed
 decimal execPrice = stock.CurrentPrice;
 bool canExecute = true;

 if (order.OrderType == OrderType.Limit)
 {
 if (!order.TargetPrice.HasValue)
 {
 canExecute = false; // invalid limit order
 }
 else
 {
 decimal target = order.TargetPrice.Value;
 if (order.Side == OrderSide.Buy)
 {
 // execute buy limit if current price <= target
 canExecute = stock.CurrentPrice <= target;
 execPrice = canExecute ? Math.Min(stock.CurrentPrice, target) : execPrice;
 }
 else
 {
 // sell limit if current price >= target
 canExecute = stock.CurrentPrice >= target;
 execPrice = canExecute ? Math.Max(stock.CurrentPrice, target) : execPrice;
 }
 }
 }
 else
 {
 // Market order: execute at current price
 execPrice = stock.CurrentPrice;
 }

 if (!canExecute)
 continue;

 int qty = order.Quantity;
 if (qty <=0)
 continue;

 // enforce trader constraints: cash for buy, holdings for sell
 if (order.Side == OrderSide.Buy)
 {
 decimal cost = execPrice * qty;
 if (trader.Portfolio.CashBalance < cost)
 {
 // insufficient funds
 continue;
 }

 // Execute buy
 trader.Portfolio.CashBalance -= cost;
 if (trader.Portfolio.OwnedStocks.TryGetValue(stock, out var owned))
 {
 trader.Portfolio.OwnedStocks[stock] = owned + qty;
 }
 else
 {
 trader.Portfolio.OwnedStocks[stock] = qty;
 }

 OnTradeExecuted(new TradeExecutedEventArgs(trader, stock, order, execPrice, qty, DateTime.UtcNow));
 }
 else // Sell
 {
 if (!trader.Portfolio.OwnedStocks.TryGetValue(stock, out var owned) || owned < qty)
 {
 // not enough shares
 continue;
 }

 // Execute sell
 trader.Portfolio.OwnedStocks[stock] = owned - qty;
 if (trader.Portfolio.OwnedStocks[stock] ==0)
 {
 trader.Portfolio.OwnedStocks.Remove(stock);
 }

 decimal proceeds = execPrice * qty;
 trader.Portfolio.CashBalance += proceeds;

 OnTradeExecuted(new TradeExecutedEventArgs(trader, stock, order, execPrice, qty, DateTime.UtcNow));
 }
 }
 }
 }

 /// <summary>
 /// Raises the TradeExecuted event.
 /// </summary>
 /// <param name="args">Event args.</param>
 protected virtual void OnTradeExecuted(TradeExecutedEventArgs args)
 {
 TradeExecuted?.Invoke(this, args);
 // Record balance history and fire balance updated
 if (TraderBalanceHistory.TryGetValue(args.Trader, out var list))
 {
 list.Add(args.Trader.Portfolio.CashBalance);
 }
 else
 {
 TraderBalanceHistory[args.Trader] = new List<decimal> { args.Trader.Portfolio.CashBalance };
 }
 BalanceUpdated?.Invoke(this, (args.Trader, args.Trader.Portfolio.CashBalance));
 }
 }
}
