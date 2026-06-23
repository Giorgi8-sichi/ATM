namespace ATM.Users;

public class TransactionHistory
{
    public DateTime transactionDate { get; init; }
    public string transactionType { get; init; }
    public double amountGEL { get; init; }
    public double amountUSD { get; init; }
    public double amountEUR { get; init; }
}