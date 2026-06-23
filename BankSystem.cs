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


    public bool ConvertCurrency(string currencyOption, double amount)
    {
        if (amount <= 0) return false;
        
        var usdPrice = 2.65;
        var eurPrice = 3.04;
        switch (currencyOption.Trim().ToLower())
        {
            case "geltousd":
                if (amount > _currentUser.amountGEL) return false;
                _currentUser.amountUSD += Math.Round(amount / usdPrice, 2);
                _currentUser.amountGEL -= amount;
                break;
            
            case "geltoeur":
                if (amount > _currentUser.amountGEL) return false; 
                _currentUser.amountEUR += Math.Round(amount / eurPrice, 2);
                _currentUser.amountGEL -= amount;
                break;
            
            case "usdtogel":
                if (amount > _currentUser.amountUSD) return false; 
                _currentUser.amountGEL += Math.Round(amount * usdPrice, 2);
                _currentUser.amountUSD -= amount;
                break;
        
            case "usdtoeur":
                if (amount > _currentUser.amountUSD) return false; 
                var usdToGel = amount * usdPrice;
                _currentUser.amountEUR += Math.Round(usdToGel / eurPrice, 2);
                _currentUser.amountUSD -= amount;
                break;
            
            case "eurtogel":
                if (amount > _currentUser.amountEUR) return false; 
                _currentUser.amountGEL += Math.Round(amount * eurPrice, 2);
                _currentUser.amountEUR -= amount;
                break;
            
            case "eurtousd":
                if (amount > _currentUser.amountEUR) return false; 
                var eurToGel = amount * eurPrice;
                _currentUser.amountUSD += Math.Round(eurToGel / usdPrice, 2); 
                _currentUser.amountEUR -= amount;
                break;
            
            default:
                return false; 
        }
        
        _currentUser.transactionHistory.Add(new TransactionHistory
        {
            transactionDate = DateTime.Now,
            transactionType = $"Convert {currencyOption.ToUpper()}",
            amountGEL = _currentUser.amountGEL,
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