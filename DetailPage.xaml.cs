using MauiDataBase_APP_non_example.ViewModels;

namespace MauiDataBase_APP_non_example;

public partial class DetailPage : ContentPage
{
    private readonly DetailViewModel vmp;

    public DetailPage(DetailViewModel vm)
	{
		InitializeComponent();
		BindingContext = vmp = vm;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await vmp.Refresh();
    }
}