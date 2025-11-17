using MauiContactsApp.ViewModels;

namespace MauiContactsApp.Views;

public partial class AddContactPage : ContentPage
{
    public AddContactPage()
    {
        InitializeComponent();
        BindingContext = new AddContactViewModel();
    }
}
