using TSmart.Views;

namespace TSmart
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage( new DashboardPage());
        }
    }
}
