using FoolCam.Interfaces;
using FoolCam.Factories;

namespace FoolCam.Pages
{
    public partial class MainPage : FlyoutPage
    {
        private ICameraView cameraView;
        bool recording = false;

        public MainPage()
        {
            InitializeComponent();
            SetupUI(this);
        }

        private void OnRecordingClick(object sender, EventArgs args)
        {

            if (recording)
            {
                recording = false;
                cameraView.StopRecording();
                btnRecord.Text = "Start";
                btnRecord.BackgroundColor = Colors.Red;
                btnRecord.BorderColor = Colors.Red;
                return;
            }
            try
            {
                cameraView.StartRecording();
                recording = true;
                btnRecord.Text = "Stop";
                btnRecord.BackgroundColor = Colors.LawnGreen;
                btnRecord.BorderColor = Colors.LawnGreen;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void OnSettingsClick(object sender, EventArgs args)
        {
            Navigation.PushAsync(new Settings());
        }

        #region Setup Application
        private void SetupUI(FlyoutPage fp)
        {
            try
            {
                var detailPage = (ContentPage)fp.Detail;
                var grid = (Grid)detailPage.Content;
                List<IView> views = grid.Children.OfType<IView>().ToList();
                grid.Children.Clear();

                cameraView = CameraViewFactory.CreateCameraView();
                cameraView.VerticalOptions = LayoutOptions.FillAndExpand;
                cameraView.HorizontalOptions = LayoutOptions.FillAndExpand;

                grid.Children.Add((View)cameraView);
                views.OfType<IView>().ToList().ForEach(view => { grid.Children.Add(view); });


                Detail = new NavigationPage(detailPage);
            }
            catch { }
        }
        #endregion
    }

}
