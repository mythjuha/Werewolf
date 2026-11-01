namespace TelegramPlatform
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
