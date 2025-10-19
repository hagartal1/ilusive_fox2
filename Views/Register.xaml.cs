using ilusive_fox1.ViewModels;
namespace ilusive_fox1.Views;

public partial class Register : ContentPage
{
	public Register()
	{
		InitializeComponent();
		BindingContext = new RegisterVM();
	}
}