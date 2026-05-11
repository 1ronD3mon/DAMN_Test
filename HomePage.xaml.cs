namespace DAMN;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        // Importante kini aron ma-load ang design gikan sa XAML
        InitializeComponent();
    }

    // Kini nga method mo-fire inig click sa button sa XAML
    private async void OnViewScheduleClicked(object sender, EventArgs e)
    {
        // Siguroha nga naka-register ang "ViewFullSchedule" sa imong AppShell.xaml.cs
        await Shell.Current.GoToAsync("ViewFullSchedule");
    }
}