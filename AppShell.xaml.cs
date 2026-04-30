namespace DAMN;

public partial class AppShell : Shell
{
    public AppShell()
    {
    

        // I-register ang mga routes dinhi para sa navigation
        Routing.RegisterRoute("LoginPage", typeof(LoginPage));
        Routing.RegisterRoute("RegisterPage", typeof(RegisterPage));
    }
}