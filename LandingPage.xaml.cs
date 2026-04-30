namespace DAMN;

public partial class LandingPage : ContentPage
{
    public LandingPage()
    {
        InitializeComponent();
    }

    private async void OnGetStartedClicked(object sender, EventArgs e)
    {
        // I-navigate sa LoginPage (siguroha nga naka-register kini sa AppShell)
        await Shell.Current.GoToAsync("//LoginPage");
    }
}