using System.Transactions;
using ATM.Users;

namespace ATM;

public class UserData
{
    public string firstName { get; set; }
    public string lastName { get; set; }
    public CardDetails cardDetails { get; set; }
    public string pinCode { get; set; }
    public List<TransactionHistory> transactionHistory { get; set; }
    
    
    public double amountGEL { get; set; } = 0;
    public double amountUSD { get; set; } = 0;
    public double amountEUR { get; set; } = 0;

}