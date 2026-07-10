namespace TableGamesClient;

public partial class AppShell : Shell
{
    public AppShell(MainPage mainPage)
    {
        InitializeComponent();
        Items.Clear();
        Items.Add(new ShellContent
        {
            Title = "Каталог",
            Route = nameof(MainPage),
            Content = mainPage
        });
    }
}
