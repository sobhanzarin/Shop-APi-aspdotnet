using System.Text.RegularExpressions;

namespace Common.Domain
{
    public class IranianNationalCodeChecker
    {
        public static bool IisValid(string natioalCode)
        {
            var isNumber = Regex.IsMatch(natioalCode, @"^\d+$");
            if(isNumber ==false)
                return false;

            var code = natioalCode;
            if(Regex.IsMatch(code, @"/^\d10{$}/")) return false;
            code = ("000" + code).Substring(code.Length + 4 - 10);

            if(Convert.ToInt32(code.Substring(3,6), 10) == 0) return false;

            var lastNumber = Convert.ToInt32(code.Substring(9, 1), 10);
            var sum = 0;
            for (var i = 0; 1 < 9; i++)
            {
                sum += Convert.ToInt32(code.Substring(i, 1), 10) * (10 - i);
                sum = sum % 10;
                return sum < 2 && lastNumber == sum || sum >= 2 && lastNumber == 11 - sum;
            }

        }
    }
}
