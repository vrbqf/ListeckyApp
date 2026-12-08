using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace ListeckyApp
{
    public partial class PlochaListecekWindow : Window
    {
        private readonly Listecek _listecek;
        private readonly ListecekDatabase _database;

        public PlochaListecekWindow(Listecek listecek, ListecekDatabase database)
        {
            InitializeComponent();
            _listecek = listecek;
            _database = database;
            DataContext = _listecek;

            Left = _listecek.X;
            Top = _listecek.Y;
        }

        private void OnWindowMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is TextBox || e.OriginalSource is ButtonBase || e.OriginalSource is CheckBox)
            {
                return;
            }

            if (e.ChangedButton == MouseButton.Left && e.LeftButton == MouseButtonState.Pressed)
            {
                DragMove();
                _listecek.X = Left;
                _listecek.Y = Top;
                _database.Uloz(_listecek);
            }
        }

        private void OnHideClick(object sender, RoutedEventArgs e)
        {
            _listecek.SkrytyNaPlose = true;
            _database.Uloz(_listecek);
            Hide();
        }

        private void OnChanged(object sender, RoutedEventArgs e)
        {
            _database.Uloz(_listecek);
        }
    }
}