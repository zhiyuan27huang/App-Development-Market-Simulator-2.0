using System;
using AppDesignMarketSimulator2.Client.Models;

namespace AppDesignMarketSimulator2.Client.Services
{
 /// <summary>
 /// Wrapper service that holds the MarketEngine and provides control methods for the simulation.
 /// </summary>
 public class SimulationService : IDisposable
 {
 private readonly MarketEngine _engine;
 private System.Timers.Timer? _timer;
 private readonly IPriceProvider _defaultProvider;
 private bool _running;

 /// <summary>
 /// Gets the underlying market engine instance.
 /// </summary>
 public MarketEngine Engine => _engine;

 /// <summary>
 /// Number of ticks processed by the simulation service.
 /// </summary>
 public int TickCount { get; private set; }

 /// <summary>
 /// Raised after each tick is processed (useful for UI updates).
 /// </summary>
 public event EventHandler? TickProcessed;

 /// <summary>
 /// Raised when the simulation is reset.
 /// </summary>
 public event EventHandler? ResetOccurred;

 /// <summary>
 /// Raised when a new trader is added through the SimulationService API.
 /// </summary>
 public event EventHandler<Trader>? TraderAdded;

 /// <summary>
 /// Initializes a new instance of <see cref="SimulationService"/>.
 /// </summary>
 /// <param name="engine">The market engine singleton.</param>
 /// <param name="defaultProvider">A default price provider to use if needed.</param>
 public SimulationService(MarketEngine engine, IPriceProvider defaultProvider)
 {
 _engine = engine ?? throw new ArgumentNullException(nameof(engine));
 _defaultProvider = defaultProvider ?? throw new ArgumentNullException(nameof(defaultProvider));
 }

 /// <summary>
 /// Adds a trader to the underlying engine and notifies listeners.
 /// </summary>
 /// <param name="trader">Trader to add.</param>
 public void AddTrader(Trader trader)
 {
 if (trader == null) throw new ArgumentNullException(nameof(trader));
 _engine.AddTrader(trader);
 OnTraderAdded(trader);
 }

 private void OnTraderAdded(Trader trader)
 {
 try
 {
 TraderAdded?.Invoke(this, trader);
 }
 catch
 {
 // swallow
 }
 }

 /// <summary>
 /// Starts the simulation loop with the specified tick interval in milliseconds.
 /// </summary>
 /// <param name="intervalMs">Interval in milliseconds between ticks. Default is1000 ms.</param>
 public void Start(int intervalMs =1000)
 {
 if (_running) return;
 _timer = new System.Timers.Timer(intervalMs);
 _timer.Elapsed += OnTimerElapsed;
 _timer.AutoReset = true;
 _timer.Start();
 _running = true;
 }

 private void OnTimerElapsed(object? sender, System.Timers.ElapsedEventArgs e)
 {
 try
 {
 Tick();
 }
 catch
 {
 // swallow to avoid timer termination
 }
 }

 /// <summary>
 /// Stops the simulation loop.
 /// </summary>
 public void Stop()
 {
 if (!_running) return;
 _timer?.Stop();
 _timer?.Dispose();
 _timer = null;
 _running = false;
 }

 /// <summary>
 /// Advances the simulation by a single tick.
 /// </summary>
 public void Tick()
 {
 _engine.ProcessTick();
 TickCount++;
 OnTickProcessed();
 }

 private void OnTickProcessed()
 {
 try
 {
 TickProcessed?.Invoke(this, EventArgs.Empty);
 }
 catch
 {
 // swallow
 }
 }

 /// <summary>
 /// Resets the simulation state: stops the loop and clears traders and stocks.
 /// Note: this is a simple reset that clears registered traders and stocks. Any additional state
 /// held elsewhere (e.g. private engine dictionaries) may remain until a full engine re-initialization is performed.
 /// </summary>
 public void Reset()
 {
 Stop();
 _engine.Traders.Clear();
 _engine.Stocks.Clear();
 TickCount =0;

 // Notify listeners that a reset occurred (e.g., charts should clear data)
 try
 {
 ResetOccurred?.Invoke(this, EventArgs.Empty);
 }
 catch
 {
 // swallow
 }
 }

 public void Dispose()
 {
 Stop();
 }
 }
}
