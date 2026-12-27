using Project.Helpers;
using System.Windows.Input;

namespace Project.ViewModels;

public class SignUpViewModel : ViewModelBase
{
    private readonly INavigation _navigation;
    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _mobile = string.Empty;
    private bool _entryAsPassword;
    private string _passwordIconCode;

    public string FirstName
    {
        get => _firstName;
        set
        {
            if (_firstName != value)
            {
                _firstName = value;
                OnPropertyChanged();
                (SignUpCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public string LastName
    {
        get => _lastName;
        set
        {
            if (_lastName != value)
            {
                _lastName = value;
                OnPropertyChanged();
                (SignUpCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public string UserEmail
    {
        get => _email;
        set
        {
            if (_email != value)
            {
                _email = value;
                OnPropertyChanged();
                (SignUpCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public string UserPassword
    {
        get => _password;
        set
        {
            if (_password != value)
            {
                _password = value;
                OnPropertyChanged();
                (SignUpCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public string Mobile
    {
        get => _mobile;
        set
        {
            if (_mobile != value)
            {
                _mobile = value;
                OnPropertyChanged();
                (SignUpCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public bool EntryAsPassword
    {
        get => _entryAsPassword;
        set
        {
            if (_entryAsPassword != value)
            {
                _entryAsPassword = value;
                OnPropertyChanged();
            }
        }
    }

    public string PasswordIconCode
    {
        get => _passwordIconCode;
        set
        {
            if (_passwordIconCode != value)
            {
                _passwordIconCode = value;
                OnPropertyChanged();
            }
        }
    }

    public ICommand ShowPasswordCommand { get; }
    public ICommand SignUpCommand { get; }
    public ICommand GoToSignInCommand { get; }

    public SignUpViewModel(INavigation navigation)
    {
        _navigation = navigation;
        _entryAsPassword = true;
        _passwordIconCode = FontHelper.CLOSED_EYE_ICON;

        ShowPasswordCommand = new Command(TogglePasswordButton);
        SignUpCommand = new Command(SignUp, Validate);
        GoToSignInCommand = new Command(NavigateToSignIn);
    }

    private void TogglePasswordButton()
    {
        if (EntryAsPassword)
            PasswordIconCode = FontHelper.OPEN_EYE_ICON;
        else
            PasswordIconCode = FontHelper.CLOSED_EYE_ICON;

        EntryAsPassword = !EntryAsPassword;
    }

    private bool Validate()
    {
        var fnameOK = !string.IsNullOrWhiteSpace(FirstName);
        var lnameOK = !string.IsNullOrWhiteSpace(LastName);
        var emailOK = !string.IsNullOrWhiteSpace(UserEmail);
        var passOK = !string.IsNullOrEmpty(UserPassword) && UserPassword.Length >= 6;
        var mobileOK = !string.IsNullOrEmpty(Mobile) && Mobile.Length == 10;

        return fnameOK && lnameOK && emailOK && passOK && mobileOK;
    }

    private async void SignUp()
    {
        var page = Application.Current?.Windows.FirstOrDefault()?.Page;

        try
        {
            if (!Validate())
            {
                if (page != null)
                {
                    await page.DisplayAlert(
                        "שגיאה",
                        "אנא מלא את כל השדות בצורה תקינה (סיסמה לפחות 6 תווים, נייד 10 ספרות).",
                        "אישור");
                }
                return;
            }

            if (page != null)
            {
                await page.DisplayAlert(
                    "הצלחה",
                    "המשתמש נרשם בהצלחה!",
                    "מעבר להתחברות");
            }

            await _navigation.PopAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"SignUp Error: {ex.Message}");
            if (page != null)
            {
                await page.DisplayAlert(
                    "שגיאה",
                    $"אירעה שגיאה: {ex.Message}",
                    "סגור");
            }
        }
    }

    private async void NavigateToSignIn()
    {
        try
        {
            await _navigation.PopAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Navigation Error: {ex.Message}");
        }
    }
}