using FoolCam.Pages;

namespace FoolCam
{
    public partial class App : Application
    {
        PageHandle PH;
        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();
            PH = new PageHandle();
        }
    }
}
