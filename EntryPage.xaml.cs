using MauiDataBase_APP_non_example.ViewModels;

namespace MauiDataBase_APP_non_example;

public partial class EntryPage : ContentPage
{
	public EntryPage(EntryViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }
}