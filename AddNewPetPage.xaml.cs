namespace DAMN;

public partial class AddNewPetPage : ContentPage
{
    public AddNewPetPage()
    {
        InitializeComponent();
    }

    private void OnNextClicked(object sender, EventArgs e)
    {
        // Susiha ang kasamtangang posisyon
        var currentIndex = StepCarousel.Position;

        // FIX para sa CS8602: Gamit og null-conditional operator (?) 
        // ug null-coalescing operator (??) aron seguradong naay value
        var itemsSource = StepCarousel.ItemsSource as Array;
        var totalItems = itemsSource?.Length ?? 0;

        if (currentIndex < totalItems - 1)
        {
            // Balhin sa sunod nga step
            StepCarousel.Position = currentIndex + 1;
        }
        else
        {
            // Kung naa na sa last step
            DisplayAlert("Success", "Pet added successfully!", "OK");
            Shell.Current.GoToAsync("..");
        }
    }
}