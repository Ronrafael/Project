using Project.Helpers;
using Project.Services;
using Project.Views;
using System.Windows.Input;

namespace Project.ViewModels;

public class SignInViewModel : ViewModelBase
{
    private readonly INavigation _navigation;
    private DBMokup _db;
    private string _userName = string.Empty;
    private string _password = string.Empty;
    private string _loginMessage = string.Empty;
    private bool _signInMessageVisible;
    private Color _signInMessageColor = Colors.Transparent;
    private bool _entryAsPassword;
    private string _passwordIconCode;

    public string UserName
    {
        get => _userName;
        set
        {
            if (_userName != value)
            {
                _userName = value;
                OnPropertyChanged();
                (SignInCommand as Command)?.ChangeCanExecute();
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
                (SignInCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public string LoginMessage
    {
        get => _loginMessage;
        set
        {
            if (_loginMessage != value)
            {
                _loginMessage = value;
                OnPropertyChanged();
            }
        }
    }

    public bool SignInMessageVisible
    {
        get => _signInMessageVisible;
        set
        {
            if (value != _signInMessageVisible)
            {
                _signInMessageVisible = value;
                OnPropertyChanged();
            }
        }
    }

    public Color SignInMessageColor
    {
        get => _signInMessageColor;
        set
        {
            if (value != _signInMessageColor)
            {
                _signInMessageColor = value;
                OnPropertyChanged();
            }
        }
    }

    public bool EntryAsPassword
    {
        get => _entryAsPassword;
        set
        {
            if (value != _entryAsPassword)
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
            if (value != _passwordIconCode)
            {
                _passwordIconCode = value;
                OnPropertyChanged();
            }
        }
    }

    public ICommand ShowPasswordCommand { get; }
    public ICommand SignInCommand { get; }
    public ICommand GoToSignUpCommand { get; }

    public SignInViewModel(INavigation navigation)
    {
        _navigation = navigation;
        _entryAsPassword = true;
        _passwordIconCode = FontHelper.CLOSED_EYE_ICON;
        _signInMessageVisible = false;
        _loginMessage = string.Empty;
        _db = new DBMokup();

        ShowPasswordCommand = new Command(TogglePassordButton);
        SignInCommand = new Command(SignIn, () =>
            !(string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(UserPassword)));

        // ניווט ל-SignUp באמצעות Lambda (לפי מצגת Lyambda)
        GoToSignUpCommand = new Command(async () => await _navigation.PushAsync(new SignUpPage()));
    }

    private void TogglePassordButton()
    {
        if (EntryAsPassword)
            PasswordIconCode = FontHelper.OPEN_EYE_ICON;
        else
            PasswordIconCode = FontHelper.CLOSED_EYE_ICON;

        EntryAsPassword = !EntryAsPassword;
    }

    private void SignIn()
    {
        SignInMessageVisible = true;
        if (_db.IsExist(UserName, UserPassword))
        {
            LoginMessage = AppMessages.SignInMessageSuccess;
            SignInMessageColor = Colors.Green;

            // מעבר למסגרת ה-AppShell לאחר התחברות
            Application.Current!.Windows[0].Page = new AppShell(new AppShellViewModel());
        }
        else
        {
            LoginMessage = AppMessages.SignMessageFail;
            SignInMessageColor = Colors.Red;
        }
    }
}