namespace DAMN;

public partial class ProfileOwner : ContentPage
{
    public ProfileOwner()
    {
        // Importante kini aron magkonektar ang XAML ug ang C# logic
        InitializeComponent();
    }

    // Kini nga method motubag inig click sa "Edit Profile" button
    private async void OnEditProfileClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Notice", "Edit Profile functionality coming soon!", "OK");
    }
}