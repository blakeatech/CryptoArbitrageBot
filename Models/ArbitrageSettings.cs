namespace CryptoArbitrageBot.Models;

public class ArbitrageSettings
{
    public int CheckIntervalSeconds { get; set; } = 10;
    public decimal MinimumProfitPercent { get; set; } = 0.5m;
    public decimal TradingFeePercent { get; set; } = 0.1m;
    public decimal WithdrawalFeePercent { get; set; } = 0.05m;
    public List<SymbolMapping> Symbols { get; set; } = new();
}

public class SymbolMapping
{
    public string CommonName { get; set; } = string.Empty;
    public string BinanceSymbol { get; set; } = string.Empty;
    public string CoinGeckoId { get; set; } = string.Empty;
}

