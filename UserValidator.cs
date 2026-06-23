namespace ATM;

public class UserValidator
{
    private List<UserData> _userData { get; set; }
    
    public UserValidator(List<UserData> userData)
    {
        _userData = userData;
    }
    
    public UserData cardValidator(string cardNumber , string cvc, string expirationData )
    {
        
        foreach (var user in _userData)
        {
            if (cardNumber.Trim()== user.cardDetails.cardNumber
                && cvc == user.cardDetails.CVC.Trim()
                && expirationData == user.cardDetails.expirationDate.Trim()
                )
            {
                return user;
            }
        }

        return null;
    }
    public UserData pinValidator(string pin)
    {
        foreach (var user in _userData)
        {
            if (pin.Trim() == user.pinCode)
            {
                return user;
            }
        }
        return null; 
    }
}