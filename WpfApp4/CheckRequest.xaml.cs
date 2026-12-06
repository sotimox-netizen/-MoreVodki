using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApp4
{
    /// <summary>
    /// Логика взаимодействия для CheckRequest.xaml
    /// </summary>
    public partial class CheckRequest : Window
    {
        internal CheckRequest(ObservableCollection<Request>  _requests)
        {
            InitializeComponent();
            KeyboardNavigationBehavior.Enable(this);
            RequestsComboBox.ItemsSource = _requests;
        }

        private void SubmitRequest_Click(object sender, RoutedEventArgs e)
        {
            string selectedText = RequestsComboBox.Text;
            MessageBox.Show(this, $"Вы выбрали заявку: {selectedText}", "Проверка заявки", MessageBoxButton.OK, MessageBoxImage.Information);

        }
        private void deniedRequest_Click(object sender, RoutedEventArgs e)
        {
            string selectedText = RequestsComboBox.Text;

        }
    }
}
