using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace CryptoArbitrageBot.Exchanges;

public class BinanceClient : IExchangeClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<BinanceClient> _logger;

    public string Name => "Binance";

    public BinanceClient(HttpClient httpClient, ILogger<BinanceClient> logger)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("https://api.binance.com");
        _logger = logger;
    }

    public async Task<decimal?> GetPriceAsync(string symbol, CancellationToken cancellationToken = default)
    {
        // Binance expects symbols like BTCUSDT, ETHUSDT
        string formatted = $"{symbol.ToUpper()}USDT";
        string endpoint = $"/api/v3/ticker/price?symbol={formatted}";

        try
        {
            var response = await _httpClient.GetStringAsync(endpoint, cancellationToken);
            using var doc = JsonDocument.Parse(response);
            string priceStr = doc.RootElement.GetProperty("price").GetString()!;
            decimal price = decimal.Parse(priceStr, System.Globalization.CultureInfo.InvariantCulture);
            
            _logger.LogDebug("Fetched {Symbol} price from Binance: ${Price}", symbol, price);
            return price;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error fetching {Symbol} from Binance", symbol);
            return null;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "JSON parsing error for {Symbol} from Binance", symbol);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error fetching {Symbol} from Binance", symbol);
            return null;
        }
    }
}
