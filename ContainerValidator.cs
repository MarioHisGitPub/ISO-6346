using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace ContainerValidatorApp
{
    public static class ContainerValidator
    {
        private static readonly Dictionary<char, int> LetterValues = new Dictionary<char, int>
        {
            {'A',10}, {'B',12}, {'C',13}, {'D',14}, {'E',15}, {'F',16}, {'G',17}, {'H',18},
            {'I',19}, {'J',20}, {'K',21}, {'L',23}, {'M',24}, {'N',25}, {'O',26}, {'P',27},
            {'Q',28}, {'R',29}, {'S',30}, {'T',31}, {'U',32}, {'V',34}, {'W',35}, {'X',36},
            {'Y',37}, {'Z',38}
        };

        public static ValidationResult Validate(string input)
        {
            string container = input.ToUpper().Replace(" ", "").Trim();

            // Check length
            if (container.Length != 10 && container.Length != 11)
            {
                return new ValidationResult
                {
                    IsValid = false,
                    Message = "❌ INVALID: Must be 10 or 11 characters\n   Format: 4 letters + 6 digits + check digit"
                };
            }

            // Format validation
            bool formatWarning = false;
            if (!Regex.IsMatch(container.Substring(0, 4), @"^[A-Z]{4}$") ||
                !Regex.IsMatch(container.Substring(4, 6), @"^\d{6}$"))
            {
                formatWarning = true;
            }

            string firstTen = container.Substring(0, 10);
            int calculated = CalculateCheckDigit(firstTen);

            if (container.Length == 10)
            {
                // No check digit provided
                string msg = $"ℹ️  Missing check digit\n   Calculated check digit: {calculated}\n   Complete number: {firstTen}{calculated}";
                if (formatWarning)
                {
                    msg = "⚠️  WARNING: Expected format is 4 letters + 6 digits + check digit\n" + msg;
                }
                return new ValidationResult
                {
                    IsValid = false,
                    Message = msg,
                    CalculatedCheckDigit = calculated
                };
            }
            else
            {
                if (!int.TryParse(container[10].ToString(), out int givenCheck))
                {
                    return new ValidationResult
                    {
                        IsValid = false,
                        Message = "❌ INVALID: Check digit must be a number (0-9)"
                    };
                }

                if (calculated == givenCheck)
                {
                    string msg = $"✅ VALID\n   Check digit {givenCheck} is correct!";
                    if (formatWarning)
                    {
                        msg = "⚠️  WARNING: Expected format is 4 letters + 6 digits + check digit\n" + msg;
                    }
                    return new ValidationResult
                    {
                        IsValid = true,
                        Message = msg,
                        CalculatedCheckDigit = calculated
                    };
                }
                else
                {
                    string msg = $"❌ INVALID\n   Expected check digit: {calculated}\n   Provided check digit: {givenCheck}";
                    if (formatWarning)
                    {
                        msg = "⚠️  WARNING: Expected format is 4 letters + 6 digits + check digit\n" + msg;
                    }
                    return new ValidationResult
                    {
                        IsValid = false,
                        Message = msg,
                        CalculatedCheckDigit = calculated
                    };
                }
            }
        }

        public static int CalculateCheckDigit(string container)
        {
            long sum = 0;

            for (int i = 0; i < container.Length; i++)
            {
                int value;

                if (char.IsLetter(container[i]))
                    value = LetterValues[container[i]];
                else if (char.IsDigit(container[i]))
                    value = container[i] - '0';
                else
                    value = 0;

                sum += value * (1L << i);
            }

            int remainder = (int)(sum % 11);
            return remainder == 10 ? 0 : remainder;
        }
    }

    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public string Message { get; set; } = string.Empty;
        public int? CalculatedCheckDigit { get; set; }
    }
}