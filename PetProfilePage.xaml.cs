namespace DAMN;

public partial class PetProfilePage : ContentPage
{
    public PetProfilePage()
    {
        // Importante kini aron ang design sa XAML mugana sa imong app
        InitializeComponent();
    }

    // Optional: Kung gusto nimo i-update ang data inig load sa page
    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Mahimo nimo usbon ang text diri pinaagi sa x:Name
        // LblPetName.Text = "Ningning updated";
    }
}