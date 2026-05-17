using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _2._1_InventoryManager_WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Product> inventory = new List<Product>();
        private string filePath = "invetory.json";
        private string tempId = string.Empty;
        public MainWindow()
        {
            InitializeComponent();
            LoadData();
            InventoryDataGrid.ItemsSource = inventory;
        }

        public void LoadData()
        {
            try
            {
                if(File.Exists(filePath))
                {
                    var jsonString = File.ReadAllText(filePath);
                    JsonSerializerOptions jsonOptions = new JsonSerializerOptions();
                    jsonOptions.PropertyNameCaseInsensitive = true;
                    inventory = JsonSerializer.Deserialize<List<Product>>(jsonString);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "ERROR", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public void SaveData()
        {
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions();
            jsonOptions.PropertyNameCaseInsensitive = true;
            var jsonString = JsonSerializer.Serialize<List<Product>>(inventory, jsonOptions);
            File.WriteAllText(filePath, jsonString);
        }
        private void TextValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex(@"[\d.]+");
            e.Handled = regex.IsMatch(e.Text);
        }
        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex(@"[^\d.]+");
            e.Handled = regex.IsMatch(e.Text);
        }
        private void AddButtonClicked(object sender, RoutedEventArgs e)
        {
            string Name = NameTextBox.Text;
            string Category = CategoryTextBox.Text;
            decimal price = 0.0m;
            int quantity = 0;
            try
            {
                if (string.IsNullOrEmpty(Name))
                    throw new Exception("Name Field Cannot be Empty");
                if (string.IsNullOrEmpty(Category))
                    Category = "Default";
                price = decimal.Parse(PriceTextBox.Text);
                quantity = Int32.Parse(QuantityTextBox.Text);
            }
            catch( Exception ex)
            {
                MessageBox.Show(ex.Message, "ERROR", MessageBoxButton.OK, MessageBoxImage.Error);
                ClearTextBoxes();
                return;
            }
            inventory.Add(new Product(Name, Category, quantity, price));
            ClearTextBoxes();
            SaveData();
            InventoryDataGrid.ItemsSource = null;
            InventoryDataGrid.ItemsSource = inventory;
        }
        private void ClearTextBoxes()
        {
            NameTextBox.Text = string.Empty;
            QuantityTextBox.Text = string.Empty;
            CategoryTextBox.Text = string.Empty;
            PriceTextBox.Text = string.Empty;
        }
        private void DeleteButtonClicked(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(tempId))
            {
                inventory.RemoveAll(prod => prod.Id.Equals(tempId));
                tempId = string.Empty;
            }
            SaveData();
            ClearTextBoxes();
            InventoryDataGrid.ItemsSource = null;
            InventoryDataGrid.ItemsSource = inventory;
        }
        private void UpdateButtonClicked(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(tempId))
            {
                Product prod = inventory.Find(prod => prod.Id.Equals(tempId));
                tempId = string.Empty;
                string Name = NameTextBox.Text;
                string Category = CategoryTextBox.Text;
                decimal price = 0.0m;
                int quantity = 0;
                try
                {
                    if (string.IsNullOrEmpty(Name))
                        throw new Exception("Name Field Cannot be Empty");
                    if (string.IsNullOrEmpty(Category))
                        Category = "Default";
                    price = decimal.Parse(PriceTextBox.Text);
                    quantity = Int32.Parse(QuantityTextBox.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "ERROR", MessageBoxButton.OK, MessageBoxImage.Error);
                    ClearTextBoxes();
                    return;
                }
                inventory.RemoveAll(prod => prod.Id.Equals(tempId));
                inventory.Add(new Product(Name, Category, quantity, price));
                ClearTextBoxes();
                SaveData();
                InventoryDataGrid.ItemsSource = null;
                InventoryDataGrid.ItemsSource = inventory;
            }
        }
        private void InventoryDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (InventoryDataGrid.SelectedItem != null)
            {
                var currentProduct = InventoryDataGrid.SelectedItem as Product;
                if(currentProduct != null)
                {
                    tempId = currentProduct.Id;
                    NameTextBox.Text = currentProduct.Name;
                    QuantityTextBox.Text = currentProduct.StockQuantity.ToString();
                    PriceTextBox.Text = currentProduct.Price.ToString();
                    CategoryTextBox.Text = currentProduct.Category;
                }
            }
        }
    }
}