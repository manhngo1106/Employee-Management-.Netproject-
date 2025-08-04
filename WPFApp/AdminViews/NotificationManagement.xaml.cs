using System.Windows;
using System.Windows.Controls;
using Repositories;
using BusinessObjects;
using System.Collections.Generic;
using System.Linq;

namespace WPFApp
{
    public partial class NotificationManagement : Window
    {
        private readonly NotificationRepository _notificationRepository;
        private readonly DepartmentRepository _departmentRepository;

        public NotificationManagement()
        {
            InitializeComponent();
            _notificationRepository = new NotificationRepository();
            _departmentRepository = new DepartmentRepository();
            LoadDepartments();
            LoadNotifications();
        }

        private void LoadNotifications()
        {
            List<Notification> notifications = _notificationRepository.GetNotifications();
            NotificationDataGrid.ItemsSource = notifications;
        }

        private void LoadDepartments()
        {
            DepartmentComboBox.ItemsSource = _departmentRepository.GetDepartments();
        }

        private void NotificationDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (NotificationDataGrid.SelectedItem is Notification selectedNotification)
            {
                DisplayNotificationDetails(selectedNotification);
            }
        }

        private void DisplayNotificationDetails(Notification notification)
        {
            TitleTextBox.Text = notification.Title;
            ContentTextBox.Text = notification.Content;
            DepartmentComboBox.SelectedValue = notification.DepartmentId;
            CreatedDatePicker.SelectedDate = notification.CreatedDate;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text) || string.IsNullOrWhiteSpace(ContentTextBox.Text))
            {
                MessageBox.Show("Tiêu đề và nội dung không được để trống!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DepartmentComboBox.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn một phòng ban!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime selectedDate = CreatedDatePicker.SelectedDate ?? DateTime.Now;
            if (selectedDate <= DateTime.Now)
            {
                MessageBox.Show("Ngày tạo phải lớn hơn ngày hiện tại!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var notification = new Notification()
            {
                Title = TitleTextBox.Text.Trim(),
                Content = ContentTextBox.Text.Trim(),
                DepartmentId = (DepartmentComboBox.SelectedItem as Department).DepartmentId,
                CreatedDate = selectedDate
            };

            try
            {
                _notificationRepository.AddNotification(notification);
                LoadNotifications();
                MessageBox.Show("Thông báo đã được thêm thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm thông báo: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (NotificationDataGrid.SelectedItem is Notification selectedNotification)
            {
                if (string.IsNullOrWhiteSpace(TitleTextBox.Text) || string.IsNullOrWhiteSpace(ContentTextBox.Text))
                {
                    MessageBox.Show("Tiêu đề và nội dung không được để trống!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (DepartmentComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn một phòng ban!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                DateTime selectedDate = CreatedDatePicker.SelectedDate ?? DateTime.Now;
                if (selectedDate <= DateTime.Now)
                {
                    MessageBox.Show("Ngày tạo phải lớn hơn ngày hiện tại!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                selectedNotification.Title = TitleTextBox.Text.Trim();
                selectedNotification.Content = ContentTextBox.Text.Trim();
                selectedNotification.DepartmentId = (DepartmentComboBox.SelectedItem as Department).DepartmentId;
                selectedNotification.CreatedDate = selectedDate;

                try
                {
                    _notificationRepository.UpdateNotification(selectedNotification);
                    LoadNotifications();
                    MessageBox.Show("Thông báo đã được cập nhật thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi cập nhật thông báo: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một thông báo để chỉnh sửa!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (NotificationDataGrid.SelectedItem is Notification selectedNotification)
            {
                _notificationRepository.RemoveNotification(selectedNotification);
                LoadNotifications();
            }
        }
    }
}
