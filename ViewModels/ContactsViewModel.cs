using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiContactsApp.Models;
using System.Collections.ObjectModel;

namespace MauiContactsApp.ViewModels;

public partial class ContactsViewModel : ObservableObject
{
   
    public ObservableCollection<MauiContactsApp.Models.Contact> Contacts => AddContactViewModel.Contacts;

    [RelayCommand]
    public async Task OpenDetailsAsync(MauiContactsApp.Models.Contact contact)
    {
        if (contact == null) return;

        await Application.Current.MainPage.Navigation.PushAsync(new Views.ContactDetailsPage(contact));
    }

    [RelayCommand]
    public async Task AddNewContactAsync()
    {
        await Application.Current.MainPage.Navigation.PushAsync(new Views.AddContactPage());
    }
}
