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
    /// Логика взаимодействия для EditAddPartner.xaml
    /// </summary>
    public partial class EditAddPartner : Page
    {
        partner _partner = new partner();

        public EditAddPartner(partner partner)
        {
            InitializeComponent();

            if (partner != null)
            {
                _partner = partner;
                btnDelete.Visibility = Visibility.Visible;
            }

            var context = master_factoryEntities.GetContext();

            var types = context.partner_type.ToList();
            cbPartnerType.ItemsSource = types;
            cbPartnerType.SelectedValuePath = "partner_type_id";
            cbPartnerType.DisplayMemberPath = "type_name";

            if (_partner.partner_type_id > 0)
            {
                cbPartnerType.SelectedValue = _partner.partner_type_id;
            }

            DataContext = _partner;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cbPartnerType.SelectedValue != null)
            {
                _partner.partner_type_id = (long)cbPartnerType.SelectedValue;
            }

            if (!ValidatePartner())
                return;

            try
            {
                var context = master_factoryEntities.GetContext();

                if (_partner.partner_id == 0)
                {
                    context.partner.Add(_partner);
                }
                else
                {
                    var partnerInDb = context.partner.FirstOrDefault(p => p.partner_id == _partner.partner_id);

                    if (partnerInDb != null)
                    {
                        partnerInDb.name_partner = _partner.name_partner;
                        partnerInDb.partner_type_id = _partner.partner_type_id;
                        partnerInDb.director = _partner.director;
                        partnerInDb.email = _partner.email;
                        partnerInDb.phone = _partner.phone;
                        partnerInDb.address = _partner.address;
                        partnerInDb.rating = _partner.rating;
                    }
                    else
                    {
                        MessageBox.Show("Партнер не найден для обновления", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }

                context.SaveChanges();
                MessageBox.Show("Данные сохранены!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.GoBack();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                var errorMessages = ex.EntityValidationErrors
                    .SelectMany(x => x.ValidationErrors)
                    .Select(x => x.ErrorMessage);

                MessageBox.Show($"Ошибки валидации:\n{string.Join("\n", errorMessages)}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidatePartner()
        {
            if (string.IsNullOrWhiteSpace(_partner.name_partner))
            {
                MessageBox.Show("Введите наименование партнера", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (_partner.partner_type_id == 0)
            {
                MessageBox.Show("Выберите тип партнера", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(_partner.director))
            {
                MessageBox.Show("Введите ФИО директора", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(_partner.phone))
            {
                MessageBox.Show("Введите телефон компании", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(_partner.inn))
            {
                MessageBox.Show("Введите ИНН компании", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (_partner.rating < 0)
            {
                MessageBox.Show("Рейтинг должен быть неотрицательным числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var context = master_factoryEntities.GetContext();

            try
            {
                if (MessageBox.Show($"Вы действительно хотите удалить партнера {_partner.name_partner}?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    var partnerToDelete = context.partner.FirstOrDefault(p => p.partner_id == _partner.partner_id);

                    if (partnerToDelete == null)
                    {
                        MessageBox.Show("Партнер не найден в базе данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    context.partner.Remove(partnerToDelete);
                    context.SaveChanges();
                    MessageBox.Show("Партнер успешно удален", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigationService.GoBack();
                }
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException dbEx)
            {
                MessageBox.Show($"Ошибка при удалении: Возможно, партнер связан с другими записями.\n{dbEx.InnerException?.Message}", "Ошибка базы данных", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnHistory_Click(object sender, RoutedEventArgs e)
        {
            if (_partner.partner_id > 0)
            {
                NavigationService?.Navigate(new History(_partner.partner_id));
            }
            else
            {
                MessageBox.Show("Сначала сохраните партнёра, чтобы просмотреть историю продаж.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
