using System;
using System.Windows;
using System.Windows.Controls;

namespace WpfAppLab11
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Встановлюю поточну дату за замовчуванням
            MyDatePicker.SelectedDate = DateTime.Today;
        }

        private void MyDatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MyDatePicker.SelectedDate == null)
            {
                ResultTextBlock.Text = "Днів до кінця року: -";
                return;
            }

            DateTime selectedDate = MyDatePicker.SelectedDate.Value.Date;
            DateTime endOfYear = new DateTime(selectedDate.Year, 12, 31);

            int daysLeft = (endOfYear - selectedDate).Days;
            if (daysLeft < 0) daysLeft = 0;

            ResultTextBlock.Text = $"До кінця {selectedDate.Year} року: {daysLeft} дн.";
        }
    }
}


