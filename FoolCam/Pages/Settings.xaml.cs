namespace FoolCam.Pages;

public partial class Settings : ContentPage
{
	private PageHandle ph;
	static int count;
    //GEHÖRT ZUM TEST DAZU
    StackLayout stackLayout = new StackLayout();
	public Settings(PageHandle ph)
	{
		InitializeComponent();

        LoadSettings();
        count = ph.prevPages.Count;
        lblMessage.Text = count + " Tabs offen";
        this.ph = ph;
        // WEITER TESTEN
        stackLayout.Add(new Label { Text = "TEST CREATION ", Margin = new Thickness(10, 25) });

    }

    private void LoadSettings()
    {
        
        lblSliderMinutes.Text = "Dauer der Aufnahme: " + double.Round(MinutesSlider.Value) + " Minuten";
    }


    public void OnLeaveClicked(object sender, EventArgs e)
	{
		if (ph != null) {
			ph.LoadPrev();
		}
    }
    private void OnSettingsClicked(object sender, EventArgs args)
    {
        ph.Navgiate(new Settings(ph));
    }
    private void HomeOnClicked(object sender, EventArgs args)
    {
        ph.BackToHome();
    }
    private void MinutesSliderOnValueChanged(object sender, EventArgs args)
    {
        lblSliderMinutes.Text = "Dauer der Aufnahme: " + double.Round(MinutesSlider.Value) + " Minuten";
    }
    private void DetectionCheckedChanged(object sender, EventArgs args)
    {

    }
    
}