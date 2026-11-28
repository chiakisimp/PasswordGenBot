namespace PasswordGenBot.Bot
{
    public class UserSettings
    {
        public bool IncludeLowercase { get; set; } = true;

        public bool IncludeUppercase { get; set; } = true;

        public bool IncludeDigits { get; set; } = true;

        public bool IncludeSpecialCharacters {  get; set; } = true;
    }
}
