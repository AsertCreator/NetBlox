namespace NetBlox.Public.Web;

public static class WebValidation
{
    public const int UsernameMinimumLength = 3;
    public const int UsernameMaximumLength = 20;

    public const int PasswordMinimumLength = 8;
    public const int PasswordMaximumLength = 200;
    public const int PasswordMinimumLatinCharacterCount = 1;
    public const int PasswordMinimumUpperCaseCount = 1;
    public const int PasswordMinimumDigitCount = 1;
    public const int PasswordMinimumSpecialCount = 1;

    public static readonly char[] UsernameAllowedSpecialCharacters = ['.', '_'];
    public static readonly char[] PasswordSpecialCharacters =
        ['!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '-', '_', '=', '+', '[', ']',
        '{', '}', '|', '\\', ':', ';', '"', '\'', '<', '>', '?', ',', '.', '/', '~', '`'];

    public static bool ValidateUsername(string username)
    {
        if (username.Length < UsernameMinimumLength || username.Length > UsernameMaximumLength)
            return false;

        for (int i = 0; i < username.Length; i++)
        {
            char character = username[i];
            bool chIsAlphaUpperCase = character >= 'A' && character <= 'Z';
            bool chIsAlphaLowerCase = character >= 'a' && character <= 'z';
            bool chIsDigit = character >= '0' && character <= '9';
            bool chIsAllowedSpecial = UsernameAllowedSpecialCharacters.Contains(character);

            if (chIsAllowedSpecial || chIsAlphaLowerCase || chIsAlphaUpperCase || chIsDigit)
                continue;

            // if the character is neither then the username isn't valid

            return false;
        }

        return true;
    }
    public static bool ValidatePassword(string password)
    {
        if (password.Length < PasswordMinimumLength || password.Length > PasswordMaximumLength)
            return false;

        int passwordHasSatisfiedUpperRequirement = 0;
        int passwordHasSatisfiedLatinRequirement = 0;
        int passwordHasSatisfiedDigitRequirement = 0;
        int passwordHasSatisfiedSpecialRequirement = 0;

        for (int i = 0; i < password.Length; i++)
        {
            char character = password[i];
            
            if (character >= 'A' && character <= 'Z')
                passwordHasSatisfiedUpperRequirement += 1;
            else if (character >= 'a' && character <= 'z')
                passwordHasSatisfiedLatinRequirement += 1;
            else if (character >= '0' && character <= '9')
                passwordHasSatisfiedDigitRequirement += 1;
            else if (PasswordSpecialCharacters.Contains(character))
                passwordHasSatisfiedSpecialRequirement += 1;
        }

        return passwordHasSatisfiedUpperRequirement >= PasswordMinimumUpperCaseCount &&
            passwordHasSatisfiedLatinRequirement >= PasswordMinimumLatinCharacterCount &&
            passwordHasSatisfiedDigitRequirement >= PasswordMinimumDigitCount &&
            passwordHasSatisfiedSpecialRequirement >= PasswordMinimumSpecialCount;
    }
}