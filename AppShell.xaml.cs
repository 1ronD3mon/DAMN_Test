using DAMN.Models;

namespace DAMN;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("LoginPage", typeof(LoginPage));
        Routing.RegisterRoute("RegisterPage", typeof(RegisterPage));
        Routing.RegisterRoute("HomePage", typeof(HomePage));
        Routing.RegisterRoute("AddNewPetPage", typeof(AddNewPetPage));
        Routing.RegisterRoute("MyPetsPage", typeof(MyPetsPage));
        Routing.RegisterRoute("ViewFullSchedule", typeof(ViewFullSchedulePage));
        Routing.RegisterRoute("ProfileOwner", typeof(ProfileOwner));
    }
}