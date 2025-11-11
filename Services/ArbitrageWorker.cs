using CryptoArbitrageBot.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CryptoArbitrageBot.Services;

public class ArbitrageWorker : BackgroundService
{
    private readonly ArbitrageService _arbitrageService;
    private readonly ILogger<ArbitrageWorker> _logger;
    private readonly ArbitrageSettings _settings;

    public ArbitrageWorker(
        ArbitrageService arbitrageService,
        ILogger<ArbitrageWorker> logger,
        IOptions<ArbitrageSettings> settings)
    {
        _arbitrageService = arbitrageService;
        _logger = logger;
        _settings = settings.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Crypto Arbitrage Bot started at {Time}", DateTimeOffset.Now);
        _logger.LogInformation("Checking every {Interval} seconds", _settings.CheckIntervalSeconds);
        _logger.LogInformation("Minimum profit threshold: {MinProfit}% (after fees)", _settings.MinimumProfitPercent);
        _logger.LogInformation("Trading fee: {TradeFee}%, Withdrawal fee: {WithdrawFee}%", 
            _settings.TradingFeePercent, _settings.WithdrawalFeePercent);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                foreach (var symbolMapping in _settings.Symbols)
                {
                    var opportunity = await _arbitrageService.CheckAsync(
                        symbolMapping.BinanceSymbol,
                        symbolMapping.CoinGeckoId,
                        stoppingToken);

                    if (opportunity != null)
                    {
                        _logger.LogInformation(
                            "💰 OPPORTUNITY FOUND! {Symbol}: BUY on {BuyExchange} @ ${BuyPrice:F2} | " +
                            "SELL on {SellExchange} @ ${SellPrice:F2} | " +
                            "Gross Profit: {GrossProfit:F2}% | Net Profit: {NetProfit:F2}%",
                            symbolMapping.CommonName,
                            opportunity.BuyExchange,
                            opportunity.BuyPrice,
                            opportunity.SellExchange,
                            opportunity.SellPrice,
                            opportunity.ProfitPercent,
                            opportunity.NetProfitPercent);
                    }
                    else
                    {
                        _logger.LogInformation("No profitable opportunity for {Symbol}", symbolMapping.CommonName);
                    }
                }

                await Task.Delay(TimeSpan.FromSeconds(_settings.CheckIntervalSeconds), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                // Expected when cancellation is requested
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in arbitrage check loop");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken); // Brief delay before retry
            }
        }

        _logger.LogInformation("Crypto Arbitrage Bot stopped at {Time}", DateTimeOffset.Now);
    }
}

