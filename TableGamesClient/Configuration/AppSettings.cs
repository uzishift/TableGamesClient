namespace TableGamesClient.Configuration;

public static class AppSettings
{
    public const string YandexClientId = "52be17facc4c42b184c3049308431254";
    public const string YandexRedirectUri = "tablegamesclient://auth";
    public const string YandexScope = "login:info login:email login:avatar";
    public const string YandexAuthorizeUrl = "https://oauth.yandex.ru/authorize";

    public static string GetApiBaseUrl()
    {
        return DeviceInfo.Platform == DevicePlatform.Android
            ? "http://10.0.2.2:5129/"
            : "http://localhost:5129/";
    }
}
