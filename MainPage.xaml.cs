namespace EBY_VSEX;

public partial class MainPage : ContentPage
{
    private string _accent = "#FF304F";

    public MainPage()
    {
        InitializeComponent();

        BoxSwitch.IsToggled = Preferences.Get("box", true);
        NameSwitch.IsToggled = Preferences.Get("names", true);
        DistanceSwitch.IsToggled = Preferences.Get("distance", false);
        SkeletonSwitch.IsToggled = Preferences.Get("skeleton", false);
        FpsSwitch.IsToggled = Preferences.Get("fps", true);
        OpacitySlider.Value = Preferences.Get("opacity", 80d);
        _accent = Preferences.Get("accent", "#FF304F");
        OpacityValue.Text = $"{OpacitySlider.Value:0}%";
        OpacitySlider.ValueChanged += (_, e) =>
            OpacityValue.Text = $"{e.NewValue:0}%";
    }

    private void SaveClicked(object sender, EventArgs e)
    {
        Preferences.Set("box", BoxSwitch.IsToggled);
        Preferences.Set("names", NameSwitch.IsToggled);
        Preferences.Set("distance", DistanceSwitch.IsToggled);
        Preferences.Set("skeleton", SkeletonSwitch.IsToggled);
        Preferences.Set("fps", FpsSwitch.IsToggled);
        Preferences.Set("opacity", OpacitySlider.Value);
        Preferences.Set("accent", _accent);
        StatusLabel.Text = "Saved successfully on this device.";
    }

    private void RedClicked(object sender, EventArgs e) => SetAccent("#FF304F");
    private void PinkClicked(object sender, EventArgs e) => SetAccent("#D94680");
    private void WhiteClicked(object sender, EventArgs e) => SetAccent("#EAEAEA");

    private void SetAccent(string color)
    {
        _accent = color;
        StatusLabel.Text = $"Accent selected: {color}. Press SAVE SETTINGS.";
    }
}
