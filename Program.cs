using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace ATM;

public enum AtmOptions
{
    CheckBalance = 1,
    Withdraw, 
    GetTransactionHistory,
    Deposit,
    ChangePinCode,
    ConvertCurrency,
    Exit
}

class Program
{
    static void Main(string[] args)
    {
        using var loggerFactory = LoggerFactory.Create(builder => 
        { 
            builder.AddConsole(); 
        });
        ILogger logger = loggerFactory.CreateLogger<Program>();
        
        
        #region JsonReader
        StreamReader jsonFilePath = new StreamReader(@"/Users/giorgisichinava/Desktop/C#/ATM/ATM/Users/User1.json");
        var jsonString = jsonFilePath.ReadToEnd();
        var userData = JsonConvert.DeserializeObject<List<UserData>>(jsonString);
        var userValidator = new UserValidator(userData);
        #endregion

        
        while (true)
        {
            Console.WriteLine("Enter card details: ");
            Console.Write("1. Card number ");
            var cardNumber = Console.ReadLine();
            Console.Write("2. CVC ");
            var cvc = Console.ReadLine();
            Console.Write("3. Expiration Date ");
            var expirationDate = Console.ReadLine();

            var cardValidator = userValidator.cardValidator(cardNumber, cvc, expirationDate);
            if (cardValidator is not null)
            {
                Console.Write("Enter Pin: ");
                var pin = Console.ReadLine();
                var pinValidator = userValidator.pinValidator(pin);
                
                if (pinValidator is not null)
                {
                    Console.WriteLine($"Hello {pinValidator.firstName} {pinValidator.lastName}");
                    logger.LogInformation($"User: {pinValidator.firstName} {pinValidator.lastName} successfully logged in ");
                    var userBank = new BankSystem(pinValidator, userData , logger);
                    var loopForAtmOption = true;
                    while (loopForAtmOption)
                    {
                        Console.WriteLine("1. Check Balance");
                        Console.WriteLine("2. Withdraw Cash");
                        Console.WriteLine("3. Last 5 Transactions");
                        Console.WriteLine("4. Deposit Cash");
                        Console.WriteLine("5. Change PIN Code");
                        Console.WriteLine("6. Convert Currency");
                        Console.WriteLine("7. Exit");
                        Console.Write("Select an option: ");

                    var input = Console.ReadLine();
                    if (Enum.TryParse<AtmOptions>(input, out AtmOptions chosenOption))
                    {
                        switch (chosenOption)
                        {
                            case AtmOptions.CheckBalance:
                                userBank.CheckBalance();
                                break;
                            case AtmOptions.Withdraw:
                                Console.Write("Enter amount to withdraw: ");
                                if (double.TryParse(Console.ReadLine(), out double withdrawAmount))
                                {
                                    var successWithdraw = userBank.Withdraw(withdrawAmount);
                                    Console.WriteLine(successWithdraw ? "Success": "Invalid amount! or insufficient funds in the account");
                                }
                                break;
                            case AtmOptions.GetTransactionHistory:
                                var transactionHistory = userBank.GetTransactionHistory();
                                Console.WriteLine("--- Last 5 Transactions ---");
                                foreach (var transaction in transactionHistory)
                                {
                                    Console.WriteLine("-----------------------------------------");
                                    Console.WriteLine($"Transaction Date: {transaction.transactionDate}");
                                    Console.WriteLine($"Transaction Type: {transaction.transactionType}");
                                    Console.WriteLine($"Amount GEL: {transaction.amountGEL}");
                                    Console.WriteLine($"Amount USD: {transaction.amountUSD}");
                                    Console.WriteLine($"Amount EUR: {transaction.amountEUR}");
                                    Console.WriteLine("-----------------------------------------");
                                }
                                break;
                            case AtmOptions.Deposit:
                                Console.Write("Enter amount to deposit: ");
                                if (double.TryParse(Console.ReadLine(), out double depositAmount))
                                {
                                    var successDeposit = userBank.Deposit(depositAmount);
                                    Console.WriteLine(successDeposit ? "Success": "Invalid amount!");
                                }
                                break;
                            case AtmOptions.ChangePinCode:
                                Console.Write("Enter new 4-digit PIN: ");
                                var newPin = Console.ReadLine();
                                var successPin = userBank.ChangePinCode(newPin);
                                Console.WriteLine(successPin ? "PIN changed successfully!" : "Invalid PIN format!" );
                                break;
                            case AtmOptions.ConvertCurrency:
                                Console.WriteLine("1.Enter currency option GelToUsd ");
                                Console.WriteLine("2.Enter currency option GelToEur ");
                                Console.WriteLine("3.Enter currency option UsdToGel ");
                                Console.WriteLine("4.Enter currency option UsdToEur ");
                                Console.WriteLine("5.Enter currency option EurToGel ");
                                Console.WriteLine("6.Enter currency option EurToUsd ");
                                Console.Write("Select an option: ");
                                var currency = Console.ReadLine();
                                Console.WriteLine("Enter amount to convert: ");
                                if (double.TryParse(Console.ReadLine(), out double crrencyConverterAmount))
                                {
                                    var successConvertCurrency = userBank.ConvertCurrency(currency, crrencyConverterAmount);
                                    Console.WriteLine(successConvertCurrency ? "Conversion successful!" : "Conversion failed!");
                                }
                                break;
                            case AtmOptions.Exit:
                                Console.WriteLine("Thank you for using my ATM :)");
                                loopForAtmOption = false;
                                break;
                            default:
                                Console.WriteLine("Invalid option! Please select 1-7.");
                                break;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Please enter a valid number!");
                    }
                    
                    }
                }
                else
                {
                    Console.WriteLine("Please provide correct pin! ");
                }
            }
            else
            {
                Console.WriteLine("Please provide correct data!");
            }
        }
    }
}