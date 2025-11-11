namespace CryptoArbitrageBot.Models;

public record ArbitrageOpportunity(
    string Symbol,
    string BuyExchange,
    string SellExchange,
    decimal BuyPrice,
    decimal SellPrice,
    decimal ProfitPercent,
    decimal NetProfitPercent);
