using FoolCam.Interfaces;
using FoolCam.Factories;
using FoolCam.Functions;

namespace FoolCam.Pages
{
    public partial class MainPage : FlyoutPage
    {
        private ICameraView cameraView;
        bool recording = false;
        private SensorService sensorService;
        bool stopUIUpdate = false;

        public MainPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            SetupUI(this);
            sensorService = new SensorService();
            stopUIUpdate = false;
            Task.Run(() => { UpdateUI(); });
        }

        protected override void OnDisappearing() {
            base.OnDisappearing();
            stopUIUpdate = true;
            sensorService.Stop();
            sensorService = null;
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

        private async void UpdateUI()
        {
            while (!stopUIUpdate)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    lblSpeed.Text = sensorService.getSpeedInKmH() + " Km/H";
                });
                await Task.Delay(500);

            }
        }
    }

}
