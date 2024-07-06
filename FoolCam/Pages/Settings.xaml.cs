namespace FoolCam.Pages;

public partial class Settings : ContentPage
{
	private PageHandle ph;
    private SettingsHandle sh;

	static int count;
    //GEHÖRT ZUM TEST DAZU
    //StackLayout stackLayout = new StackLayout();
	public Settings(PageHandle ph)
	{
		InitializeComponent();
        sh = new SettingsHandle();
        LoadSettings();
        count = ph.prevPages.Count;
        this.ph = ph;

    }

    // LOAD ALL SETTINGS
    private void LoadSettings()
    {

        /*
         * 
         * Maybe read a File or save settings in registry and load it from here
         * 
         */
        int index = 0;
        int value = this.sh.getBufferByIndex(index);
        while (value != -1)
        {
            BufferPicker.Items.Add(value + " Minuten");
            value = this.sh.getBufferByIndex(++index);
        }
        BufferPicker.SelectedIndex = this.sh.getBufferIndex();


        index = 0;
        value = this.sh.getFpsByIndex(index);
        while (value != -1)
        {
            FramesPicker.Items.Add(value + " FPS");
            value = this.sh.getFpsByIndex(++index);
        }
        FramesPicker.SelectedIndex = this.sh.getFPSIndex();

        index = 0;
        value = this.sh.getResByIndex(index);
        while (value != -1)
        {
            ResolutionPicker.Items.Add(value + "p");
            value = this.sh.getResByIndex(++index);
        }
        ResolutionPicker.SelectedIndex = this.sh.getResIndex();
        AutoSave.IsChecked = this.sh.getAutoSaveState();
    }

    // EVENTHANDLER
    public void OnExitClicked(object sender, EventArgs e)
	{
		if (ph != null) {
			ph.LoadPrev();
		}
    }
    private void OnAutoSaveChanged(object sender, EventArgs args)
    {
        this.sh.setAutoSaveState(AutoSave.IsChecked);
    }
    private void OnBufferPickerChanged(object sender, EventArgs args)
    {
        this.sh.setBufferIndex(BufferPicker.SelectedIndex);
    }
    private void OnResolutionPickerChanged(object sender, EventArgs args)
    {
        this.sh.setBufferIndex(ResolutionPicker.SelectedIndex);
    }
    private void OnFramesPickerChanged(object sender, EventArgs args)
    {
        this.sh.setBufferIndex(FramesPicker.SelectedIndex);
    }

}