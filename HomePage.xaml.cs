using DAMN.Models;

namespace DAMN;

public partial class HomePage : ContentPage
{
    // Logged-in user
    public User CurrentUser { get; private set; }

    // Track current page for bottom navigation
    private string currentPage = "Home";

    // Dynamic icons for bottom nav (pre-colored images)
    public string HomeIcon => currentPage == "Home" ? "home_active.png" : "home.png";
    public string PetsIcon => currentPage == "Pets" ? "pawprint_active.png" : "pawprint.png";
    public string AppointmentsIcon => currentPage == "Appointments" ? "calendar_active.png" : "calendar.png";
    public string ProfileIcon => currentPage == "Profile" ? "user_active.png" : "user.png";

    public HomePage()
    {
        InitializeComponent();

        CurrentUser = App.LoggedInUser ?? new User { FirstName = "Guest" };
        BindingContext = this; // use page as BindingContext for both greeting and icons
    }

    private void SetCurrentPage(string page)
    {
        currentPage = page;
        OnPropertyChanged(nameof(HomeIcon));
        OnPropertyChanged(nameof(PetsIcon));
        OnPropertyChanged(nameof(AppointmentsIcon));
        OnPropertyChanged(nameof(ProfileIcon));
    }

    private async void OnHomeClicked(object sender, EventArgs e)
    {
        SetCurrentPage("Home");
        await Shell.Current.GoToAsync("//HomePage");
    }

    private async void OnPetsClicked(object sender, EventArgs e)
    {
        SetCurrentPage("Pets");
        await Shell.Current.GoToAsync("//MyPetsPage");
    }

    private async void OnAppointmentsClicked(object sender, EventArgs e)
    {
        SetCurrentPage("Appointments");
        await Shell.Current.GoToAsync("//ViewFullSchedulePage");
    }

    private async void OnProfileClicked(object sender, EventArgs e)
    {
        SetCurrentPage("Profile");
        await Shell.Current.GoToAsync("//ProfileOwner");
    }

    private async void OnViewScheduleClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//ViewFullSchedulePage");
    }
}