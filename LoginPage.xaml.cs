using DAMN.Models;

namespace DAMN;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent(); // this works if Build Action = MauiXaml
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string email = TxtEmail.Text?.Trim() ?? string.Empty;
        string password = TxtPassword.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert("Input Error", "Please fill in all fields.", "OK");
            return;
        }

        var user = await App.Database.LoginUserAsync(email, password);

        if (user is null)
        {
            await DisplayAlert("Login Failed", "Invalid email or password.", "OK");
            return;
        }

        App.LoggedInUser = user; // set the logged-in user globally

        await DisplayAlert("Success", $"Welcome, {user.FirstName}!", "OK");

        await Shell.Current.GoToAsync("//HomePage"); // navigate to home
    }

    private async void GoToRegister(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("RegisterPage");
    }
}