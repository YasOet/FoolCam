namespace FoolCam.Pages;

public partial class Settings : ContentPage
{
	private PageHandle ph;
	static int count;
    //GEHÖRT ZUM TEST DAZU
    //StackLayout stackLayout = new StackLayout();
	public Settings(PageHandle ph)
	{
		InitializeComponent();

        LoadSettings();
        count = ph.prevPages.Count;
        this.ph = ph;
        // WEITER TESTEN
        //stackLayout.Add(new Label { Text = "TEST CREATION ", Margin = new Thickness(10, 25) });

    }

    private void LoadSettings()
    {
        BufferPicker.SelectedIndex = 0;
        ResolutionPicker.SelectedIndex = 0;
        FramesPicker.SelectedIndex = 0;
    }


    public void OnExitClicked(object sender, EventArgs e)
	{
		if (ph != null) {
			ph.LoadPrev();
		}
    }
    private void DetectionCheckedChanged(object sender, EventArgs args)
    {

    }
    
}