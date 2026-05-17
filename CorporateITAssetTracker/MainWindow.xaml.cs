using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CorporateITAssetTracker
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string ConnectionString = DatabaseHelper.ConnectionString;
        public MainWindow()
        {
            InitializeComponent();
            DatabaseHelper.InitializeDatabase();
            DatabaseHelper.GetAllPersonnel();
            PersonnelDataGrid.ItemsSource = null;
            PersonnelDataGrid.ItemsSource = DatabaseHelper.GetAllPersonnel();
            AssetsDataGrid.ItemsSource = null;
            AssetsDataGrid.ItemsSource = new List<Asset>();
            //Personnel person = new Personnel("Fawaz Salimanu", "Software", "f.salimanu@acompany.com");
            //DatabaseHelper.AddPersonnel(person);
            //Debug.WriteLine("\n"+ DatabaseHelper.GetAllPersonnel().Count + "\n");
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            PersonnelDataGrid.ItemsSource = null;
            PersonnelDataGrid.ItemsSource = DatabaseHelper.GetSomePersonnel(SearchBox.Text);
        }
        private void AddEmployeeButton_Click(object sender, RoutedEventArgs e)
        {
            string fullName = FullNameTextBox.Text;
            string department = DepartmentTextBox.Text;
            string email = EmailTextBox.Text;

            if (!string.IsNullOrEmpty(fullName) && !string.IsNullOrEmpty(department) && !string.IsNullOrEmpty(email))
            {
                Personnel newPersonnel = new Personnel(fullName, department, email);
                DatabaseHelper.AddPersonnel(newPersonnel);
                FullNameTextBox.Clear();
                DepartmentTextBox.Clear();
                EmailTextBox.Clear();

                PersonnelDataGrid.ItemsSource = null;
                PersonnelDataGrid.ItemsSource = DatabaseHelper.GetAllPersonnel();
            }
            else
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void AssignAsset_Click(object sender, RoutedEventArgs e)
        {
            string assetName = AssetNameTextBox.Text;
            string category = CategoryTextBox.Text;
            string serialNumber = SerialNumberTextBox.Text;
            string issueDate = IssueDateTextBox.Text;
            string expDate = ExpiryDateTextBox.Text;
            string ownerId = ownerIdTextBox.Text;

            if(!string.IsNullOrEmpty(assetName) && !string.IsNullOrEmpty(category) && !string.IsNullOrEmpty(serialNumber) && !string.IsNullOrEmpty(issueDate) && !string.IsNullOrEmpty(ownerId))
            {
                try
                {
                    Asset asset = new Asset(ownerId, category, assetName, serialNumber, issueDate, expDate);
                    DatabaseHelper.AddAsset(asset);
                    AssetNameTextBox.Clear();
                    CategoryTextBox.Clear();
                    SerialNumberTextBox.Clear();
                    IssueDateTextBox.Clear();
                    ExpiryDateTextBox.Clear();
                    ownerIdTextBox.Clear();
                }
                catch (Exception ex)
                {
                    ownerIdTextBox.Clear();
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void PersonnelDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Personnel person = (Personnel)PersonnelDataGrid.SelectedItem;
            if (person != null)
            {
                PersonnelNameLabel.Content = person.FullName;
                AssetsDataGrid.ItemsSource = null;
                AssetsDataGrid.ItemsSource = DatabaseHelper.GetAssetsByOwner(person.Id);
            }
        }
    }
}
