using DAMN.Models;

namespace DAMN;

public class AddNewPetPage : ContentPage
{
    public AddNewPetPage()
    {
        Title = "Add New Pet";
        BackgroundColor = Color.FromArgb("#FFFDF8");

        // Step 2 controls
        var entryName = new Entry { Placeholder = "Pet Name" };
        var entryBreed = new Entry { Placeholder = "Breed" };
        var entryAge = new Entry { Placeholder = "Age", Keyboard = Keyboard.Numeric };
        string selectedPetType = "Dog"; // Default type

        // Layout
        Content = new VerticalStackLayout
        {
            Padding = 20,
            Spacing = 15,
            Children =
            {
                new Label { Text = "Enter Pet Details", FontAttributes = FontAttributes.Bold, FontSize = 24 },

                entryName,
                entryBreed,
                entryAge,

                new Button
                {
                    Text = "Save Pet",
                    BackgroundColor = Color.FromArgb("#3C280D"),
                    TextColor = Colors.White,
                    Command = new Command(async () =>
                    {
                        string name = entryName.Text?.Trim() ?? "";
                        string breed = entryBreed.Text?.Trim() ?? "";
                        int.TryParse(entryAge.Text, out int age);

                        if (string.IsNullOrWhiteSpace(name))
                        {
                            await DisplayAlert("Error", "Please enter your pet's name.", "OK");
                            return;
                        }

                        if (App.LoggedInUser == null)
                        {
                            await DisplayAlert("Error", "No logged-in user found.", "OK");
                            return;
                        }

                        var pet = new Pet
                        {
                            Name = name,
                            Type = selectedPetType,
                            Breed = breed,
                            Age = age,
                            UserId = App.LoggedInUser.Id
                        };

                        await App.Database.AddPetAsync(pet);

                        await DisplayAlert("Success", $"{name} added successfully!", "OK");
                        await Shell.Current.GoToAsync("//MyPetsPage");
                    })
                }
            }
        };
    }
}