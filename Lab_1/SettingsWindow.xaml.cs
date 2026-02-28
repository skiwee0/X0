using System.Windows;

namespace TicTacToe
{
    public partial class SettingsWindow : Window
    {
        public string SymbolX { get; private set; }
        public string SymbolO { get; private set; }

        public SettingsWindow(string currentSymbolX, string currentSymbolO)
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
            SymbolXTextBox.Text = currentSymbolX;
            SymbolOTextBox.Text = currentSymbolO;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string newX = SymbolXTextBox.Text.Trim();
            string newO = SymbolOTextBox.Text.Trim();

            if (string.IsNullOrEmpty(newX) || string.IsNullOrEmpty(newO))
            {
                MessageBox.Show("Символы не могут быть пустыми!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (newX == newO)
            {
                MessageBox.Show("Символы игроков должны быть разными!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SymbolX = newX;
            SymbolO = newO;
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}