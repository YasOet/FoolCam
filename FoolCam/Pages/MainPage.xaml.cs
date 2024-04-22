namespace FoolCam.Pages;

public partial class MainPage : ContentPage
{
    int count = 0;
    private PageHandle ph = new PageHandle();

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCounterClicked(object sender, EventArgs e)
    {
        count++;

        if (count == 1)
            CounterBtn.Text = $"Clicked {count} time";
        else
            CounterBtn.Text = $"Clicked {count} times";

        SemanticScreenReader.Announce(CounterBtn.Text);
    }

    private void OnSettingsClicked(object sender, EventArgs args)
    {
        ph.Navgiate(new Settings(ph));
    }

}
