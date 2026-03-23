using PhoneNumbers;

namespace Infrastructre.Helpers
{
    public static class PhoneNumberHelper
    {
        private static readonly PhoneNumberUtil _phoneUtil = PhoneNumberUtil.GetInstance();

        public static string? NormalizePhoneNumber(string? rawPhoneNumber)
        {
            if (string.IsNullOrWhiteSpace(rawPhoneNumber))
                return null;

            rawPhoneNumber = rawPhoneNumber.Trim();

            // Fix common mistake (missing +)
            if (!rawPhoneNumber.StartsWith("+") &&
                (rawPhoneNumber.StartsWith("972") || rawPhoneNumber.StartsWith("970")))
            {
                rawPhoneNumber = "+" + rawPhoneNumber;
            }

            try
            {
                PhoneNumber number = rawPhoneNumber.StartsWith("+")
                    ? _phoneUtil.Parse(rawPhoneNumber, null)
                    : _phoneUtil.Parse(rawPhoneNumber, GuessRegionFromPrefix(rawPhoneNumber));

                var type = _phoneUtil.GetNumberType(number);
                if (!_phoneUtil.IsValidNumber(number) ||
                    (type != PhoneNumberType.MOBILE && type != PhoneNumberType.FIXED_LINE_OR_MOBILE))
                    return null;

                string national = number.NationalNumber.ToString();

                // If Palestinian or Israeli mobile starting with 5 → convert to 059
                if ((number.CountryCode == 970 || number.CountryCode == 972) && national.StartsWith("5"))
                {
                    return "0" + national;
                }

                // All other valid numbers
                return _phoneUtil.Format(number, PhoneNumberFormat.E164);
            }
            catch (NumberParseException)
            {
                return null;
            }
        }

        private static string GuessRegionFromPrefix(string digits)
        {
            digits = new string(digits.Where(char.IsDigit).ToArray());

            // Palestine & Israel
            if (digits.StartsWith("059")) return "PS";
            if (digits.StartsWith("05")) return "IL";

            // Jordan
            if (digits.StartsWith("079")) return "JO";

            // Egypt
            if (digits.StartsWith("01")) return "EG";

            // Lebanon
            if (digits.StartsWith("03")) return "LB";

            // Saudi Arabia
            if (digits.StartsWith("05")) return "SA";

            // UAE
            if (digits.StartsWith("05")) return "AE";

            // Morocco
            if (digits.StartsWith("06") || digits.StartsWith("07")) return "MA";

            // Algeria
            if (digits.StartsWith("05") || digits.StartsWith("06") || digits.StartsWith("07")) return "DZ";

            // Iraq
            if (digits.StartsWith("07")) return "IQ";

            // Germany (mobile numbers start with 15, 16, 17)
            if (digits.StartsWith("15") || digits.StartsWith("16") || digits.StartsWith("17")) return "DE";

            // UK
            if (digits.StartsWith("07")) return "GB";

            // France
            if (digits.StartsWith("06") || digits.StartsWith("07")) return "FR";

            // Spain
            if (digits.StartsWith("6") || digits.StartsWith("7")) return "ES";

            // Turkey
            if (digits.StartsWith("05")) return "TR";

            // India
            if (digits.StartsWith("9") || digits.StartsWith("8") || digits.StartsWith("7")) return "IN";

            // Pakistan
            if (digits.StartsWith("03")) return "PK";

            // Philippines
            if (digits.StartsWith("09")) return "PH";

            // Indonesia
            if (digits.StartsWith("08")) return "ID";

            // US/Canada
            if (digits.Length == 10 && digits.StartsWith("2") || digits.StartsWith("3") || digits.StartsWith("4") ||
                digits.StartsWith("5") || digits.StartsWith("6") || digits.StartsWith("7") || digits.StartsWith("8") || digits.StartsWith("9"))
                return "US";

            // Russia
            if (digits.StartsWith("89")) return "RU";

            // Brazil
            if (digits.StartsWith("9")) return "BR";

            // Nigeria
            if (digits.StartsWith("080") || digits.StartsWith("081") || digits.StartsWith("090")) return "NG";

            // Fallback
            return "PS";
        }

        public static string? ToLocalPalestinianFormat(string? rawPhoneNumber)
        {
            if (string.IsNullOrWhiteSpace(rawPhoneNumber))
                return null;

            rawPhoneNumber = rawPhoneNumber.Trim();

            // Pre-fix common international formats to allow parsing
            if (!rawPhoneNumber.StartsWith("+") && (rawPhoneNumber.StartsWith("972") || rawPhoneNumber.StartsWith("970")))
            {
                rawPhoneNumber = "+" + rawPhoneNumber;
            }

            try
            {
                var number = _phoneUtil.Parse(rawPhoneNumber, "PS");

                if (!_phoneUtil.IsValidNumber(number) ||
                    _phoneUtil.GetNumberType(number) != PhoneNumberType.MOBILE)
                    return null;

                // Palestinian number in E164 is +970592763545 => convert to 0592763545
                if (number.CountryCode == 970)
                {
                    var national = number.NationalNumber.ToString();
                    if (national.StartsWith("5"))
                        return "0" + national;
                }

                // Israeli number in E164 is +9725xxxxxxxx => treat as Palestinian 059xxxxxxx
                if (number.CountryCode == 972 && number.NationalNumber.ToString().StartsWith("5"))
                {
                    var national = number.NationalNumber.ToString();
                    return "0" + national;
                }

                return null; // not a recognized mobile in PS or converted range
            }
            catch (NumberParseException)
            {
                return null;
            }
        }
    }
}
