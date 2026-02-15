using System.Windows;
using System.Windows.Controls;

namespace Restaurant
{
    public partial class PaymentWindow : Window
    {
        // Seçilen ödeme yöntemini bu değişkende saklayacağız
        public string SelectedPaymentMethod { get; private set; } = "";

        public PaymentWindow(decimal amount)
        {
            InitializeComponent();
            txtFinalAmount.Text = $"{amount:C2}";
        }

        private void BtnCash_Click(object sender, RoutedEventArgs e)
        {
            SelectedPaymentMethod = "Nakit";
            this.DialogResult = true; // Pencere "Tamam" diyerek kapandı
            this.Close();
        }

        private void BtnCredit_Click(object sender, RoutedEventArgs e)
        {
            SelectedPaymentMethod = "Kredi Kartı";
            this.DialogResult = true;
            this.Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false; // İptal edildi
            this.Close();
        }
        private void BtnMealCard_Click(object sender, RoutedEventArgs e)
        {
            if (cmbMealCards.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir yemek kartı firması seçiniz.", "Uyarı");
                return;
            }

            // Seçilen kartın adını al (Örn: "Multinet")
            string cardName = (cmbMealCards.SelectedItem as ComboBoxItem).Content.ToString();

            // Ödeme tipi olarak bunu ayarla
            SelectedPaymentMethod = cardName; 

            this.DialogResult = true;
            this.Close();
        }
    }
}