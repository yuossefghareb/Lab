using Lab.Views;

namespace Lab
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));
            Routing.RegisterRoute(nameof(CompanyDetailsPage), typeof(CompanyDetailsPage));
        }
    }
}
