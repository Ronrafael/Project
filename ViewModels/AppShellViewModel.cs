using Project.Views;
using System.Windows.Input;

namespace Project.ViewModels;

public class AppShellViewModel : ViewModelBase
{
    public bool IsAdmin => (App.Current as App)?.CurrentUser?.IsAdmin ?? false;

    public ICommand LogoutCommand { get; }
    public ICommand SomeCommand { get; }

    public AppShellViewModel()
    {
        LogoutCommand = new Command(Logout);
        SomeCommand = new Command(DoSomething);
    }

    private async void DoSomething()
    {
        var page = Application.Current?.Windows.FirstOrDefault()?.Page;
        if (page != null)
        {
            await page.DisplayAlert("MenuItem", "הכפתור המותאם אישית נלחץ!", "אישור");
        }
    }

    private void Logout()
    {
        (App.Current as App)!.CurrentUser = null;
        OnPropertyChanged(nameof(IsAdmin));
        Application.Current!.Windows[0].Page = new NavigationPage(new SignInPage());
    }
}