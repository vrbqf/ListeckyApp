using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ListeckyApp
{
    public partial class MainWindow : Window
    {
        private readonly ListecekDatabase _database = new ListecekDatabase();
        private readonly Dictionary<int, PlochaListecekWindow> _otevrenaOkna = new Dictionary<int, PlochaListecekWindow>();
        public ObservableCollection<Listecek> Listecky { get; } = new ObservableCollection<Listecek>();

        public MainWindow()
        {
            InitializeComponent();
            NotesItemsControl.ItemsSource = Listecky;
            NactiListecky();
            OtevriAktivniListeckyNaPlose();
        }

        private void NactiListecky()
        {
            Listecky.Clear();
            var jenNesplnene = FilterComboBox?.SelectedIndex == 1;

            foreach (var item in _database.NactiVse())
            {
                if (!jenNesplnene || !item.Splneno)
                {
                    Listecky.Add(item);
                }
            }
        }
        
        private void OnFilterChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded)
            {
                return;
            }

            NactiListecky();
        }

        private void OtevriAktivniListeckyNaPlose()
        {
            foreach (var item in Listecky.Where(x => x.NaPlose && !x.SkrytyNaPlose))
            {
                ZobrazListecekNaPlose(item);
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
                Splneno = false,
                X = 120,
                Y = 120,
                NaPlose = false,
                SkrytyNaPlose = false
            };

            _database.Uloz(novyListecek);
            Listecky.Add(novyListecek);
            NoteTextBox.Clear();
        }

        private void OnNoteTextBoxKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                OnAddClick(sender, e);
                e.Handled = true;
            }
        }
        
        private void OnToDesktopClick(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element && element.Tag is int id)
            {
                var listecek = Listecky.FirstOrDefault(x => x.Id == id);
                if (listecek == null)
                {
                    return;
                }

                listecek.NaPlose = true;
                listecek.SkrytyNaPlose = false;
                _database.Uloz(listecek);
                ZobrazListecekNaPlose(listecek);
            }
        }

        private void ZobrazListecekNaPlose(Listecek listecek)
        {
            if (_otevrenaOkna.TryGetValue(listecek.Id, out var existujiciOkno))
            {
                existujiciOkno.Left = listecek.X;
                existujiciOkno.Top = listecek.Y;
                existujiciOkno.Show();
                existujiciOkno.Activate();
                return;
            }

            var okno = new PlochaListecekWindow(listecek, _database);
            _otevrenaOkna[listecek.Id] = okno;
            okno.Show();
        }
        

        private void OnNoteChanged(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element && element.DataContext is Listecek listecek)
            {
                _database.Uloz(listecek);
            }
        }

        private void OnDeleteClick(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element && element.Tag is int id)
            {
                if (_otevrenaOkna.TryGetValue(id, out var okno))
                {
                    okno.Close();
                    _otevrenaOkna.Remove(id);
                }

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