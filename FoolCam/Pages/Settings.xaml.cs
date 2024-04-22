namespace FoolCam.Pages;

public partial class Settings : ContentPage
{
	private PageHandle ph;
	static int count;
	public Settings(PageHandle ph)
	{
		InitializeComponent();
        count = ph.prevPages.Count;
        lblMessage.Text = count + " Tabs offen";
        this.ph = ph;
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

    }
}