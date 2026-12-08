using System;

namespace HMS.Desktop.Utils
{
    /// <summary>
    /// Shared input validation helpers for CSV-backed forms.
    /// </summary>
    public static class ValidationHelper
    {
        /// <summary>
        /// Validates that a required text field is non-empty and does not contain commas.
        /// </summary>
        public static bool IsValidCsvText(string value, out string error)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                error = "Field cannot be empty.";
                return false;
            }

            if (value.Contains(","))
            {
                error = "Commas (,) are not allowed in text fields.";
                return false;
            }

            error = string.Empty;
            return true;
        }

        /// <summary>
        /// Validates a positive integer age within a sensible human range.
        /// </summary>
        public static bool TryParseValidAge(string text, out int age)
        {
            if (int.TryParse((text ?? string.Empty).Trim(), out age) && age > 0 && age <= 150)
            {
                return true;
            }

            age = 0;
            return false;
        }
    }
}
