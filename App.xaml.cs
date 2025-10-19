using ilusive_fox1.ModelsLogic;

namespace ilusive_fox1
{ 

    public partial class App : Application
    {
        public User user = new();
        public App()
        {
            InitializeComponent();
            MainPage = new AppShell();
        }
    }
}
