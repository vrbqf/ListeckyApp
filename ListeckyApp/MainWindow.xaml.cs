using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ListeckyApp
{
    public partial class MainWindow : Window
    {
        private readonly ListecekDatabase _database = new ListecekDatabase();
        public ObservableCollection<Listecek> Listecky { get; } = new ObservableCollection<Listecek>();

        public MainWindow()
        {
            InitializeComponent();
            NotesItemsControl.ItemsSource = Listecky;
            NactiListecky();
        }

        private void NactiListecky()
        {
            Listecky.Clear();
            foreach (var item in _database.NactiVse())
            {
                Listecky.Add(item);
            }
        }

        private void OnAddClick(object sender, RoutedEventArgs e)
        {
            var text = NoteTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(text))
            {
                return;
            }

            var selectedItem = ColorComboBox.SelectedItem as ComboBoxItem;
            var barva = selectedItem != null && selectedItem.Tag != null
                ? selectedItem.Tag.ToString()
                : "#FFF59D";

            var novyListecek = new Listecek
            {
                Text = text,
                Barva = barva ?? "#FFF59D",
                Splneno = false
            };

            _database.Uloz(novyListecek);
            Listecky.Add(novyListecek);
            NoteTextBox.Clear();
        }

        private void OnNoteChanged(object sender, RoutedEventArgs e)
        {
            var element = sender as FrameworkElement;
            var listecek = element != null ? element.DataContext as Listecek : null;
            if (listecek != null)
            {
                _database.Uloz(listecek);
            }
        }

        private void OnDeleteClick(object sender, RoutedEventArgs e)
        {
            var element = sender as FrameworkElement;
            if (element != null && element.Tag is int id)
            {
                _database.Smaz(id);
                var existujici = Listecky.FirstOrDefault(x => x.Id == id);
                if (existujici != null)
                {
                    Listecky.Remove(existujici);
                }
            }
        }
    }
}