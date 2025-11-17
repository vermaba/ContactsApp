using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiContactsApp.Models;
using System.Collections.ObjectModel;

namespace MauiContactsApp.ViewModels;

public partial class AddContactViewModel : ObservableObject
{
    [ObservableProperty]
    string name;

    [ObservableProperty]
    string email;

    [ObservableProperty]
    string phone;

    [ObservableProperty]
    string description;

    public static ObservableCollection<MauiContactsApp.Models.Contact> Contacts { get; } = new();

    [RelayCommand]
    public async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Email))
            return;

        var contact = new MauiContactsApp.Models.Contact
        {
            Name = Name.Trim(),
            Email = Email.Trim(),
            Phone = Phone?.Trim(),
            Description = Description?.Trim()
        };

        Contacts.Add(contact);

        await Application.Current.MainPage.Navigation.PushAsync(new Views.ContactsPage());

        Name = Email = Phone = Description = string.Empty;
    }
}
