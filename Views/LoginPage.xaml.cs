using ilusive_fox1.ViewModels;
namespace ilusive_fox1.Views;


public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
        InitializeComponent();
        BindingContext = new LogInVM();
	}
}