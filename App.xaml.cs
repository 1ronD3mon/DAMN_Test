using DAMN.Models;
using DAMN.Services;

namespace DAMN
{
    public partial class App : Application
    {
        public static UserDatabase Database { get; private set; } = null!;
        public static User? LoggedInUser { get; set; }

        public App()
        {
            InitializeComponent(); // Requires App.xaml to exist

            // Use cross-platform MAUI FileSystem
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "petcare.db3");
            Database = new UserDatabase(dbPath);
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Use AppShell as main window
            return new Window(new AppShell());
        }
    }
}