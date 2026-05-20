using System;

namespace AppDesignMarketSimulator2.Client.Models
{
 /// <summary>
 /// Represents a person/trader in the simulation.
 /// </summary>
 public class Trader
 {
 private string _name = string.Empty;
 private Portfolio _portfolio = new Portfolio();
 private ITradingStrategy? _strategy;

 /// <summary>
 /// Gets or sets the trader's name.
 /// </summary>
 public string Name
 {
 get => _name;
 set => _name = value ?? throw new ArgumentNullException(nameof(value));
 }

 /// <summary>
 /// Gets or sets the trader's portfolio.
 /// </summary>
 public Portfolio Portfolio
 {
 get => _portfolio;
 set => _portfolio = value ?? throw new ArgumentNullException(nameof(value));
 }

 /// <summary>
 /// Gets or sets the trading strategy assigned to the trader.
 /// </summary>
 public ITradingStrategy? Strategy
 {
 get => _strategy;
 set => _strategy = value;
 }

 /// <summary>
 /// The starting cash balance assigned when the trader was created. Used to compute P/L.
 /// </summary>
 public decimal StartingCash { get; set; }
 }
}
