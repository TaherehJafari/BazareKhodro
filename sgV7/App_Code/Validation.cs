using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


public class Validation
{
    public static bool IsMobileNumber(string mobile)
    {
        try
        {
            mobile = mobile.Trim();
            if ((mobile.Length < 10) && (mobile.Length >= 0))
                return false;

            string hh = mobile.Substring(0, 3);
            string hh2 = mobile.Substring(0, 4);
            string hh3 = mobile.Substring(0, 2);
            if (hh3 == "98")
                mobile = mobile.Substring(2);
            if (hh == "+98")
                mobile = mobile.Substring(3);
            if (hh2 == "0098")
                mobile = mobile.Substring(4);
            string myN = mobile.Substring(0, 2);
            string myN2 = mobile.Substring(0, 1);
            if ((myN == "09") || (myN2 == "9"))
            {
                if ((mobile.Length == 10) || (mobile.Length == 11))
                {
                    if (mobile.Substring(0, 1) != "0" && mobile.Length == 10)
                        mobile = "0" + mobile;

                    if (mobile.Length == 11 && mobile.Substring(0, 1) == "0")
                    {
                        Int64 converted = Convert.ToInt64(mobile.Remove(0, 1));
                        return true;
                    }
                    else
                        return false;
                }
                else
                    return false;
            }
            else
                return false;
        }
        catch
        {
            return false;
        }
    
    
    }

    public static bool CheckEmailAddress(string EmailAddress)
    {
        if (System.Text.RegularExpressions.Regex.IsMatch(EmailAddress, @"^([0-9a-zA-Z]([-.\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\w]*[0-9a-zA-Z]\.)+[a-zA-Z]{2,9})$"))
       
           return true;
       
        else

            return false;
        
    
    
    }
}