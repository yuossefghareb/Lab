using Lab.Model;

namespace Lab.Views;

[QueryProperty(nameof(SelectedCompany), "SelectedCompany")]
public partial class CompanyDetailsPage : ContentPage
{
    private Company _selectedCompany;
    public Company SelectedCompany
    {
        get => _selectedCompany;
        set { _selectedCompany = value; OnPropertyChanged(); }
    }

    public CompanyDetailsPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    private async void OnNextClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Notification", "Action completed!", "OK");
    }
}