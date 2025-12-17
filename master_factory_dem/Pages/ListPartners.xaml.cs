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

using master_factory_dem.Model;

namespace master_factory_dem.Pages
{
    /// <summary>
    /// Логика взаимодействия для ListPartners.xaml
    /// </summary>
    public partial class ListPartners : Page
    {
        public ListPartners()
        {
            InitializeComponent();

            var partners = master_factoryEntities.GetContext().partner.ToList();
            ListViewPartner.ItemsSource = partners;
            DataContext = this;
        }
        private void LoadPartners()
        {
            try
            {
                using (var context = new master_factoryEntities())
                {
                    var partners = context.partner
                     .Include("partner_type")
                     .Include("partner_products.product")
                     .ToList();

                    ListViewPartner.ItemsSource = partners;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAddPartner_Click(object sender, RoutedEventArgs e)
        {
           NavigationService.Navigate(new EditAddPartner(null));
        }
        private void ListViewPartner_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ListViewPartner.SelectedItem is partner selectedPartner)
            {
                if (selectedPartner != null)
                {
                   NavigationService.Navigate(new EditAddPartner(selectedPartner));
                }
                else
                {
                    MessageBox.Show($"Партнер не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            var context = master_factoryEntities.GetContext();
            if (Visibility == Visibility.Visible)
            {
                context.ChangeTracker.Entries().ToList().ForEach(p => p.Reload());
                ListViewPartner.ItemsSource = context.partner.ToList();
            }
        }
    }
}
