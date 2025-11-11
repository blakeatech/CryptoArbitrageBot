# Crypto Arbitrage Bot

A C# console application that monitors cryptocurrency prices across multiple exchanges (Binance and CoinGecko) to identify arbitrage opportunities in real-time.

## Features

- ✅ Real-time price monitoring from multiple exchanges
- ✅ Parallel API calls for improved performance
- ✅ Realistic profit calculations including trading and withdrawal fees
- ✅ Proper dependency injection with IHttpClientFactory
- ✅ Structured logging with Serilog (console and file output)
- ✅ Configurable settings via appsettings.json
- ✅ Graceful shutdown with cancellation tokens
- ✅ Robust error handling

## Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

## How to Run

1. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

2. **Build the project:**
   ```bash
   dotnet build
   ```

3. **Run the application:**
   ```bash
   dotnet run
   ```

4. **Stop the application:**
   - Press `Ctrl+C` to gracefully shutdown

## Configuration

Edit `appsettings.json` to customize settings:

```json
{
  "ArbitrageSettings": {
    "CheckIntervalSeconds": 10,        // How often to check prices
    "MinimumProfitPercent": 0.5,       // Minimum net profit to report
    "TradingFeePercent": 0.1,          // Fee per trade (0.1% = typical exchange fee)
    "WithdrawalFeePercent": 0.05,      // Withdrawal/transfer fee
    "Symbols": [                       // Cryptocurrencies to monitor
      {
        "CommonName": "bitcoin",
        "BinanceSymbol": "BTC",        // Binance uses BTC
        "CoinGeckoId": "bitcoin"       // CoinGecko uses bitcoin
      }
    ]
  }
}
```

## How It Works

1. **Symbol Mapping**: Each exchange uses different identifiers (Binance: "BTC", CoinGecko: "bitcoin")
2. **Price Fetching**: Queries all exchanges in parallel every N seconds
3. **Opportunity Detection**: Compares prices across exchanges
4. **Fee Calculation**: Factors in trading fees (buy + sell) and withdrawal fees
5. **Profit Analysis**: Only reports opportunities above the minimum threshold

### Profit Calculation Formula

```
Gross Profit % = ((Sell Price - Buy Price) / Buy Price) × 100
Total Fees % = (Trading Fee × 2) + Withdrawal Fee
Net Profit % = Gross Profit % - Total Fees %
```

## Project Structure

```
CryptoArbitrageBot/
├── Exchanges/
│   ├── IExchangeClient.cs      # Interface for exchange clients
│   ├── BinanceClient.cs         # Binance API integration
│   └── CoinGeckoClient.cs       # CoinGecko API integration
├── Models/
│   ├── ArbitrageOpportunity.cs  # Opportunity data model
│   ├── PriceQuote.cs            # Price quote data model
│   └── ArbitrageSettings.cs     # Configuration models
├── Services/
│   ├── ArbitrageService.cs      # Core arbitrage logic
│   └── ArbitrageWorker.cs       # Background worker service
├── Program.cs                    # Application entry point
├── appsettings.json             # Configuration file
└── CryptoArbitrageBot.csproj    # Project file
```

## Output Example

```
[10:30:45 INF] Starting Crypto Arbitrage Bot
[10:30:45 INF] Checking every 10 seconds
[10:30:45 INF] Minimum profit threshold: 0.5% (after fees)
[10:30:47 INF] 💰 OPPORTUNITY FOUND! bitcoin: BUY on CoinGecko @ $43250.00 | SELL on Binance @ $43750.00 | Gross Profit: 1.16% | Net Profit: 0.91%
[10:30:57 INF] No profitable opportunity for bitcoin
```

## Logs

Logs are written to:
- **Console**: Real-time output
- **File**: `logs/arbitrage-YYYY-MM-DD.log` (rolling daily logs)

## Important Notes

⚠️ **This is an educational project demonstrating C# best practices. It is NOT production-ready for actual trading.**

Real-world considerations not implemented:
- Actual order execution
- Account balance verification
- Order book depth analysis
- Slippage calculation
- Network latency compensation
- API rate limiting
- Authentication for private APIs
- Real withdrawal times (can take minutes to hours)

## Best Practices Implemented

- ✅ Dependency Injection (DI)
- ✅ IHttpClientFactory for proper HTTP client management
- ✅ Structured logging with Serilog
- ✅ Options pattern for configuration
- ✅ Async/await throughout
- ✅ Cancellation token support
- ✅ Null reference type safety
- ✅ Record types for immutable data models
- ✅ SOLID principles
- ✅ Separation of concerns

## License

MIT

