using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace CryptoArbitrageBot.Exchanges;

public class CoinGeckoClient : IExchangeClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<CoinGeckoClient> _logger;

    public string Name => "CoinGecko";

    public CoinGeckoClient(HttpClient httpClient, ILogger<CoinGeckoClient> logger)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("https://api.coingecko.com/api/v3");
        _logger = logger;
    }

    public async Task<decimal?> GetPriceAsync(string symbol, CancellationToken cancellationToken = default)
    {
        // CoinGecko uses lowercase IDs like "bitcoin", "ethereum"
        string symbolLower = symbol.ToLower();
        string endpoint = $"/simple/price?ids={symbolLower}&vs_currencies=usd";

        try
        {
            var response = await _httpClient.GetStringAsync(endpoint, cancellationToken);
            using var doc = JsonDocument.Parse(response);
            
            if (!doc.RootElement.TryGetProperty(symbolLower, out var symbolElement))
            {
                _logger.LogWarning("Symbol {Symbol} not found in CoinGecko response", symbol);
                return null;
            }

            decimal price = symbolElement.GetProperty("usd").GetDecimal();
            _logger.LogDebug("Fetched {Symbol} price from CoinGecko: ${Price}", symbol, price);
            return price;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error fetching {Symbol} from CoinGecko", symbol);
            return null;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "JSON parsing error for {Symbol} from CoinGecko", symbol);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error fetching {Symbol} from CoinGecko", symbol);
            return null;
        }
    }
}
