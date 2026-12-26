namespace Werewolf.Telegram
{
    public class TelegramSettings
    {
        public String ApiToken { get; }

        public TelegramSettings(String apiToken)
        {
            this.ApiToken = apiToken;
        }
    }
}
