using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiContactsApp.Models;

namespace MauiContactsApp.ViewModels;

public partial class ContactDetailsViewModel : ObservableObject
{
    [ObservableProperty]
    private MauiContactsApp.Models.Contact contact;

    public ContactDetailsViewModel(MauiContactsApp.Models.Contact selectedContact)
    {
        Contact = selectedContact;
    }

    [RelayCommand]
    public async Task GoBackAsync()
    {
        await Application.Current.MainPage.Navigation.PopAsync();
    }
}
