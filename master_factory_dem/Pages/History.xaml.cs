using master_factory_dem.Model;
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

namespace master_factory_dem.Pages
{
    /// <summary>
    /// Логика взаимодействия для History.xaml
    /// </summary>
    public partial class History : Page
    {
        public History(long partnerId)
        {
            InitializeComponent();
            LoadSalesHistory(partnerId);
        }

        private void LoadSalesHistory(long partnerId)
        {
            var db = master_factoryEntities.GetContext();
            var sales = db.partner_products
                .Include("product")
                .Where(pp => pp.partner_id == partnerId)
                .OrderByDescending(pp => pp.date)
                .ToList();

            SalesHistoryListView.ItemsSource = sales;
        }
    }
}