using MauiContactsApp.ViewModels;

namespace MauiContactsApp.Views;

public partial class ContactsPage : ContentPage
{
    public ContactsPage()
    {
        InitializeComponent();
        BindingContext = new ContactsViewModel();
    }
}
