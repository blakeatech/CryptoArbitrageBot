using CryptoArbitrageBot.Exchanges;
using CryptoArbitrageBot.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CryptoArbitrageBot.Services;

public class ArbitrageService
{
    private readonly IEnumerable<IExchangeClient> _exchangeClients;
    private readonly ILogger<ArbitrageService> _logger;
    private readonly ArbitrageSettings _settings;

    public ArbitrageService(
        IEnumerable<IExchangeClient> exchangeClients,
        ILogger<ArbitrageService> logger,
        IOptions<ArbitrageSettings> settings)
    {
        _exchangeClients = exchangeClients;
        _logger = logger;
        _settings = settings.Value;
    }

    public async Task<ArbitrageOpportunity?> CheckAsync(
        string binanceSymbol, 
        string coinGeckoSymbol,
        CancellationToken cancellationToken = default)
    {
        var prices = new List<PriceQuote>();

        // Fetch prices from all exchanges in parallel
        var fetchTasks = _exchangeClients.Select(async client =>
        {
            // Use different symbol format for each exchange
            string symbol = client.Name switch
            {
                "Binance" => binanceSymbol,
                "CoinGecko" => coinGeckoSymbol,
                _ => binanceSymbol
            };

            var price = await client.GetPriceAsync(symbol, cancellationToken);
            return (Client: client, Price: price, Symbol: symbol);
        });

        var results = await Task.WhenAll(fetchTasks);

        // Filter out failed requests (null prices)
        foreach (var (client, price, symbol) in results)
        {
            if (price.HasValue && price.Value > 0)
            {
                prices.Add(new PriceQuote(client.Name, symbol, price.Value));
            }
            else
            {
                _logger.LogWarning("Failed to fetch price from {Exchange}", client.Name);
            }
        }

        // Need at least 2 exchanges to compare
        if (prices.Count < 2)
        {
            _logger.LogWarning("Insufficient price data (only {Count} exchanges responded)", prices.Count);
            return null;
        }

        var minQuote = prices.MinBy(p => p.Price)!;
        var maxQuote = prices.MaxBy(p => p.Price)!;

        // Calculate gross profit percentage
        var grossProfitPercent = (maxQuote.Price - minQuote.Price) / minQuote.Price * 100;

        // Calculate net profit after fees
        // Fees: buying fee + selling fee + withdrawal fee
        var totalFeePercent = (_settings.TradingFeePercent * 2) + _settings.WithdrawalFeePercent;
        var netProfitPercent = grossProfitPercent - totalFeePercent;

        _logger.LogDebug(
            "Arbitrage check: Buy {BuyEx} @ ${BuyPrice:F2}, Sell {SellEx} @ ${SellPrice:F2}, " +
            "Gross: {Gross:F2}%, Net: {Net:F2}%",
            minQuote.Exchange, minQuote.Price, maxQuote.Exchange, maxQuote.Price, 
            grossProfitPercent, netProfitPercent);

        // Only return opportunity if net profit exceeds minimum threshold
        return netProfitPercent > _settings.MinimumProfitPercent
            ? new ArbitrageOpportunity(
                minQuote.Symbol,
                minQuote.Exchange,
                maxQuote.Exchange,
                minQuote.Price,
                maxQuote.Price,
                grossProfitPercent,
                netProfitPercent)
            : null;
    }
}
