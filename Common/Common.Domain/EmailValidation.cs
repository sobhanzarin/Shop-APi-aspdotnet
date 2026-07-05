using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Common.Domain
{
    public static class EmailValidation
    {
        public static bool IsValidEmail(this  string email)
        {
            if(string.IsNullOrEmpty(email))
                return false;
            try
            {
                email = Regex.Replace(email, @"(@)(.+)$", "ss"
                    , RegexOptions.None, TimeSpan.FromMilliseconds(200));

                string DomainMapper(Match match)
                {
                    var idn = new IdnMapping();
                    string domainName = idn.GetAscii(match.Groups[2].Value);
                    return match.Groups[1].Value + domainName;
                }
            }catch (RegexMatchTimeoutException)
            {
                return false;
            }catch (ArgumentException)
            {
                return false; 
            }

            try
            {
                return Regex.IsMatch(email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                    RegexOptions.IgnoreCase, TimeSpan.FromMicroseconds(250)
                    );
            } catch(RegexMatchTimeoutException)
            {
                return false; 
            }
        }
    }
}
