using Project.ViewModels;

namespace Project.Views;

public partial class SignInPage : ContentPage
{
    public SignInPage()
    {
        InitializeComponent();
        BindingContext = new SignInViewModel(this.Navigation);
    }
}