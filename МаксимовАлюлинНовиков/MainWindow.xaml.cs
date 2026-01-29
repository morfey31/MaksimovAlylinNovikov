using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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

namespace МаксимовАлюлинНовиков
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            CategoryCmb.ItemsSource = App.context.AssetCategories.ToList();
            CategoryCmb.DisplayMemberPath = "CategoryName";

            DepartmentCmb.ItemsSource = App.context.Departments.ToList();
            DepartmentCmb.DisplayMemberPath = "DepartmentName";

            AssignetCmb.ItemsSource = App.context.Employees.ToList();
            AssignetCmb.DisplayMemberPath = "LastName";

            AssetsLv.ItemsSource = App.context.Assets.ToList();
        }

        private void CategoryCmb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Filter();

        }

        private void DepartmentCmb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Filter();
        }

        private void AssignetCmb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Filter();
        }

        private void AddAssetBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void ResetBtn_Click(object sender, RoutedEventArgs e)
        {
            CategoryCmb.Text = string.Empty;
            DepartmentCmb.Text = string.Empty;
            AssignetCmb.Text = string.Empty;
            AssetsLv.ItemsSource = App.context.Assets.ToList();
        }

        private void AssetsLv_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void Filter()
        {
            var qwer = App.context.Assets.ToList();

            if (CategoryCmb.Text != string.Empty)
            {
                qwer = qwer.Where(a => a.CategoryID == CategoryCmb.SelectedIndex + 1).ToList();
            }
            if (DepartmentCmb.Text != string.Empty)
            {
                qwer = qwer.Where(a => a.DepartmentID == DepartmentCmb.SelectedIndex + 1).ToList();
            }
            if (AssignetCmb.Text != string.Empty)
            {
                qwer = qwer.Where(a => a.AssignedTo == AssignetCmb.SelectedIndex + 1).ToList();
            }

            AssetsLv.ItemsSource = qwer;
        }
    }
}
