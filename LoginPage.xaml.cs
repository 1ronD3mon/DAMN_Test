namespace DAMN;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent(); // Essential for finding x:Name controls
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        // Now 'TxtUsername' and 'TxtPassword' will be recognized
        string user = TxtUsername.Text;
        string pass = TxtPassword.Text;

        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
        {
            await DisplayAlert("Input Error", "Palihug og fill-up sa tanan fields.", "OK");
        }
        else
        {
            await DisplayAlert("Success", $"Welcome, {user}!", "OK");
            // await Shell.Current.GoToAsync("//DashboardPage");
        }
    }

    private async void GoToRegister(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("RegisterPage");
    }
}