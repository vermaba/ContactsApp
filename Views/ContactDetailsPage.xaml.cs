using MauiContactsApp.Models;
using MauiContactsApp.ViewModels;

namespace MauiContactsApp.Views;

public partial class ContactDetailsPage : ContentPage
{
    public ContactDetailsPage(MauiContactsApp.Models.Contact contact)
    {
        InitializeComponent();
        BindingContext = new ContactDetailsViewModel(contact);
    }
}
