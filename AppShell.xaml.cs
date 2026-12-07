namespace MauiDataBase_APP_non_example
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(DetailPage), typeof(DetailPage));
            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
        }
    }
}
