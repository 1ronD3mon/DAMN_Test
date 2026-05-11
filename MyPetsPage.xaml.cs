using DAMN.Models;

namespace DAMN;

public partial class MyPetsPage : ContentPage
{
    private List<Pet> allPets = new();

    public MyPetsPage()
    {
        InitializeComponent();
        LoadPets();
    }

    private async void LoadPets()
    {
        var userId = App.LoggedInUser?.Id;
        if (userId == null)
        {
            await DisplayAlert("Error", "No logged-in user found.", "OK");
            return;
        }

        allPets = await App.Database.GetUserPetsAsync(userId.Value);
        PetsCollection.ItemsSource = allPets;
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(e.NewTextValue))
        {
            PetsCollection.ItemsSource = allPets;
        }
        else
        {
            PetsCollection.ItemsSource = allPets
                .Where(p => p.Name.Contains(e.NewTextValue, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }

    private async void OnAddNewPetClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//AddNewPetPage");
    }
}