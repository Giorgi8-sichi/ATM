using ATM.Users;
using Newtonsoft.Json;
using Microsoft.Extensions.Logging;

namespace ATM;

public class BankSystem
{
    public UserData _currentUser { get; set; }
    public List<UserData> _allUserDatas { get; set; }
    private readonly ILogger _logger;
    public BankSystem(UserData currentUser, List<UserData> allUserDatas , ILogger logger)
    {
        _currentUser = currentUser;
        _allUserDatas = allUserDatas;
        _logger = logger;
    }
    public void CheckBalance()
    {
        Console.WriteLine($"{_currentUser.firstName} your balance is: ");
        Console.WriteLine($"GEL:{_currentUser.amountGEL:F2}");
        Console.WriteLine($"USD:{_currentUser.amountUSD:F2}");
        Console.WriteLine($"EUR:{_currentUser.amountEUR:F2}");
        _currentUser.transactionHistory.Add(new TransactionHistory
        {
            transactionDate = DateTime.Now,
            transactionType = "CheckBalance",
            amountGEL = 0,
            amountUSD = 0,
            amountEUR = 0,
        });
        SaveChanges();
    }
    
    public bool Withdraw(double amount)
    {
        if (amount < 0) return false;
        if (amount > _currentUser.amountGEL) return false;
        _currentUser.amountGEL -= amount;
        
        _currentUser.transactionHistory.Add(new TransactionHistory
        {
            transactionDate = DateTime.Now,
            transactionType = "Withdraw",
            amountGEL = amount,
            amountUSD = 0,
            amountEUR = 0,
        });
        SaveChanges();
        return true;
        
    }
    
    public List<TransactionHistory> GetTransactionHistory()
    {
        return _currentUser.transactionHistory
            .OrderByDescending(x => x.transactionDate)
            .Take(5)
            .ToList();
    }

    public bool Deposit(double amount)
    {
        if (amount < 0) return false;
        
        _currentUser.amountGEL += amount;
        
        _currentUser.transactionHistory.Add(new TransactionHistory
        {
            transactionDate = DateTime.Now,
            transactionType = "Deposit",
            amountGEL = amount,
            amountUSD = 0,
            amountEUR = 0,
        });
        SaveChanges();
        return true;
    }
    public bool ChangePinCode(string newPin)
    {
        if (newPin.Trim().Length != 4 || !int.TryParse(newPin, out _)) return false;
        _currentUser.pinCode = newPin;
        _currentUser.transactionHistory.Add(new TransactionHistory
        {
            transactionDate = DateTime.Now,
            transactionType = "ChangePinCode",
            amountGEL = 0,
            amountUSD = 0,
            amountEUR = 0,
        });
        SaveChanges();
        return true;
    }


    public bool ConvertCurrency(string currency, double amountGEL)
    {
        if (amountGEL < 0) return false;
        if (amountGEL > _currentUser.amountGEL) return false;
        
        var usdPrice = 2.65;
        var eurPrice = 3.04;

        if (currency.Trim().ToLower() == "usd")
        {
            var calculateUSD = amountGEL / usdPrice;
            _currentUser.amountUSD += Math.Round(calculateUSD, 2);
        }
        else if (currency.Trim().ToLower() == "eur")
        {
            var calculateEUR = amountGEL / eurPrice;
            _currentUser.amountEUR += Math.Round(calculateEUR, 2);
        }
        else
        {
            return false;
        }
        _currentUser.amountGEL -= amountGEL;
        
        _currentUser.transactionHistory.Add(new TransactionHistory
        {
            transactionDate = DateTime.Now,
            transactionType = "ConvertCurrency",
            amountGEL = amountGEL,
            amountUSD = _currentUser.amountUSD,
            amountEUR = _currentUser.amountEUR,
        });
        SaveChanges();
        return true;
    }

    private void SaveChanges()
    {
        try
        {
            var jsonFilePath = @"/Users/giorgisichinava/Desktop/C#/ATM/ATM/Users/User1.json";
            var settings = new JsonSerializerSettings 
            { 
                Formatting = Newtonsoft.Json.Formatting.Indented
            };
            string updatedJson = JsonConvert.SerializeObject(_allUserDatas, settings);
            File.WriteAllText(jsonFilePath, updatedJson);
        }
        catch (IOException ex)
        {
            _logger.LogError(ex, "The data could not be written to the database.");
            throw;
        }
        
    }
}