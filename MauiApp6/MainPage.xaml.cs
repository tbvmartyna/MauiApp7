using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

namespace MauiApp6
{
    public partial class MainPage : ContentPage
    {
        private int _selectedPackagePrice = 0;
        private int _peopleCount = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnFirmPickerChanged(object sender, EventArgs e)
        {
            if (firmPicker.SelectedItem != null)
            {
                selectedFirmLabel.Text = $"Wybrana firma: {firmPicker.SelectedItem}";
            }
        }

        private void OnPackageChecked(object sender, CheckedChangedEventArgs e)
        {
            if (sender is RadioButton rb && e.Value)
            {
                _selectedPackagePrice = int.Parse(rb.Value.ToString());
                UpdateTotalPrice();
            }
        }

        private void PeopleStepper_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            _peopleCount = (int)e.NewValue;
            peopleLabel.Text = $"Liczba osób: {_peopleCount}";
            UpdateTotalPrice();
        }

        private void UpdateTotalPrice()
        {
            int total = _selectedPackagePrice + (_peopleCount * 100);
            totalPriceLabel.Text = $"Łączna cena: {total} zł";
        }

        private async void OnRegisteredButtonClicked(object sender, EventArgs e)
        {
            string name = NameEntry.Text;
            string email = EmailEntry.Text;
            string firm = firmPicker.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(firm))
            {
                await DisplayAlert("Błąd", "Imię, email i firma są wymagane.", "OK");
                return;
            }

            int total = _selectedPackagePrice + (_peopleCount * 100);

            string summary =
                $"Imię: {name}\n" +
                $"Email: {email}\n" +
                $"Firma: {firm}\n" +
                $"Data spotkania: {datePicker.Date:yyyy-MM-dd}\n" +
                $"Pakiet: {_selectedPackagePrice} zł\n" +
                $"Osoby towarzyszące: {_peopleCount}\n" +
                $"Łączna kwota: {total} zł";

            await DisplayAlert("Rejestracja zakończona", summary, "OK");
        }
    }
}
