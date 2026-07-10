using Android.App;
using Android.Content;
using Microsoft.Maui.Authentication;

namespace TableGamesClient.Platforms.Android;

[Activity(NoHistory = true, Exported = true)]
[IntentFilter(
    [Intent.ActionView],
    Categories = [Intent.CategoryDefault, Intent.CategoryBrowsable],
    DataScheme = CallbackScheme)]
public class WebAuthenticationCallbackActivity : WebAuthenticatorCallbackActivity
{
    public const string CallbackScheme = "tablegamesclient";
}
