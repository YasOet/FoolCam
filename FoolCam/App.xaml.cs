using FoolCam.Pages;

namespace FoolCam
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            var navPage = new NavigationPage(new MainPage());
            navPage.BarBackground = Colors.Transparent;
            navPage.BarTextColor = Colors.White;

            MainPage = navPage;
        }
    }
}
