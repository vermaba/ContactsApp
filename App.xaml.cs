using MauiContactsApp.Views;

namespace MauiContactsApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState activationState)
    {
        return new Window(new NavigationPage(new AddContactPage()));
    }
}
