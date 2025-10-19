using ilusive_fox1.ViewModels;
namespace ilusive_fox1.Views;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
		BindingContext = new MainPageVM();
	}
}