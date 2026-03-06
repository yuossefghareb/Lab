using Lab.Model;

namespace Lab.Views;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
        // Sample Data
        // In HomePage.xaml.cs
        CompaniesCollection.ItemsSource = new List<Company>
{
    new Company {
        Id = 1,
        Name = "JOE RFF",
        SubTitle = "Free Cash",
        Image = "https://placehold.co/100x100/333/white?text=JOE" // Example Link
    },
    new Company {
        Id = 2,
        Name = "IF JOE",
        SubTitle = "Free Latin Soap",
        Image = "https://placehold.co/100x100/555/white?text=IF"
    }
};
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Company selected)
        {
            var navigationParameter = new Dictionary<string, object> { { "SelectedCompany", selected } };
            await Shell.Current.GoToAsync(nameof(CompanyDetailsPage), navigationParameter);
            ((CollectionView)sender).SelectedItem = null; // Reset selection
        }
    }
}