using Project.ViewModels;

namespace Project.Views;

public partial class SignUpPage : ContentPage
{
    public SignUpPage()
    {
        InitializeComponent();
        BindingContext = new SignUpViewModel(this.Navigation);
    }
}