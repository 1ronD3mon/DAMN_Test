namespace DAMN;

public partial class RegisterPage : ContentPage
{
    public RegisterPage()
    {
        InitializeComponent(); // Mao ni ang nagsumpay sa XAML ug C#
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        // Pagsusi kung naay sulod ang fields
        if (string.IsNullOrWhiteSpace(TxtEmail.Text) || string.IsNullOrWhiteSpace(TxtPassword.Text))
        {
            await DisplayAlert("Error", "Palihug og fill-up sa tanan fields.", "OK");
            return;
        }

        // Kung malampuson ang registration
        await DisplayAlert("Success", "Account created successfully!", "OK");

        // Mobalik sa Login Page
        await Shell.Current.GoToAsync("..");
    }

    private async void OnLoginTapped(object sender, EventArgs e)
    {
        // Mobalik sa Login Page kung i-tap ang "Login here"
        await Shell.Current.GoToAsync("..");
    }
}