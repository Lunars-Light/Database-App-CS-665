using MauiDataBase_APP_non_example.ViewModels;

namespace MauiDataBase_APP_non_example
{
    public partial class MainPage : ContentPage
    {
        private readonly MainViewModel vmp;
        public MainPage(MainViewModel vm)
        {
            InitializeComponent();
            BindingContext = vmp = vm;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await ((MainViewModel)BindingContext).RefreshCommand.ExecuteAsync(null);
            await vmp.Refresh();
        }


    }
}
