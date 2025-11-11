namespace CryptoArbitrageBot.Exchanges;

public interface IExchangeClient
{
    string Name { get; }
    Task<decimal?> GetPriceAsync(string symbol, CancellationToken cancellationToken = default);
}

