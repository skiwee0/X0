using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace TicTacToe
{
    public partial class MainWindow : Window
    {
        private char currentPlayer = 'X';
        private bool gameActive = true;
        private int movesCount = 0;

        private int totalGames = 0;
        private int winsX = 0;
        private int winsO = 0;
        private int draws = 0;

        private string symbolX = "X";
        private string symbolO = "O";

        public MainWindow()
        {
            InitializeComponent();
            NewGame();
            UpdateStatsDisplay();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;

            if (button.Content.ToString() != "" || !gameActive)
                return;

            string playerNumber = (currentPlayer == 'X') ? "1" : "2";

            button.Content = (currentPlayer == 'X') ? symbolX : symbolO;

            if (currentPlayer == 'X')
                button.Foreground = Brushes.Red;
            else
                button.Foreground = Brushes.Blue;

            movesCount++;

            if (CheckWinByButtons(currentPlayer))
            {
                StatusText.Text = $"Победил игрок {playerNumber}!";
                StatusText.Foreground = Brushes.Green;
                gameActive = false;
                HighlightWinningLine(currentPlayer);

                totalGames++;
                if (currentPlayer == 'X')
                    winsX++;
                else
                    winsO++;
                UpdateStatsDisplay();
                return;
            }

            if (movesCount >= 9)
            {
                StatusText.Text = "Игра окончена - ничья!";
                StatusText.Foreground = Brushes.Gray;
                gameActive = false;

                totalGames++;
                draws++;
                UpdateStatsDisplay();
                return;
            }

            currentPlayer = (currentPlayer == 'X') ? 'O' : 'X';
            string nextPlayerNumber = (currentPlayer == 'X') ? "1" : "2";
            StatusText.Text = $"Ход игрока {nextPlayerNumber}";
            StatusText.Foreground = Brushes.Black;
        }

        private bool CheckWinByButtons(char player)
        {
            string symbol = (player == 'X') ? symbolX : symbolO;

            if (Btn00.Content.ToString() == symbol && Btn01.Content.ToString() == symbol && Btn02.Content.ToString() == symbol)
                return true;
            if (Btn10.Content.ToString() == symbol && Btn11.Content.ToString() == symbol && Btn12.Content.ToString() == symbol)
                return true;
            if (Btn20.Content.ToString() == symbol && Btn21.Content.ToString() == symbol && Btn22.Content.ToString() == symbol)
                return true;

            if (Btn00.Content.ToString() == symbol && Btn10.Content.ToString() == symbol && Btn20.Content.ToString() == symbol)
                return true;
            if (Btn01.Content.ToString() == symbol && Btn11.Content.ToString() == symbol && Btn21.Content.ToString() == symbol)
                return true;
            if (Btn02.Content.ToString() == symbol && Btn12.Content.ToString() == symbol && Btn22.Content.ToString() == symbol)
                return true;

            if (Btn00.Content.ToString() == symbol && Btn11.Content.ToString() == symbol && Btn22.Content.ToString() == symbol)
                return true;
            if (Btn02.Content.ToString() == symbol && Btn11.Content.ToString() == symbol && Btn20.Content.ToString() == symbol)
                return true;

            return false;
        }

        private void HighlightWinningLine(char player)
        {
            Brush winBrush = Brushes.LightGreen;
            string symbol = (player == 'X') ? symbolX : symbolO;

            if (Btn00.Content.ToString() == symbol && Btn01.Content.ToString() == symbol && Btn02.Content.ToString() == symbol)
            {
                Btn00.Background = winBrush; Btn01.Background = winBrush; Btn02.Background = winBrush;
            }
            if (Btn10.Content.ToString() == symbol && Btn11.Content.ToString() == symbol && Btn12.Content.ToString() == symbol)
            {
                Btn10.Background = winBrush; Btn11.Background = winBrush; Btn12.Background = winBrush;
            }
            if (Btn20.Content.ToString() == symbol && Btn21.Content.ToString() == symbol && Btn22.Content.ToString() == symbol)
            {
                Btn20.Background = winBrush; Btn21.Background = winBrush; Btn22.Background = winBrush;
            }

            if (Btn00.Content.ToString() == symbol && Btn10.Content.ToString() == symbol && Btn20.Content.ToString() == symbol)
            {
                Btn00.Background = winBrush; Btn10.Background = winBrush; Btn20.Background = winBrush;
            }
            if (Btn01.Content.ToString() == symbol && Btn11.Content.ToString() == symbol && Btn21.Content.ToString() == symbol)
            {
                Btn01.Background = winBrush; Btn11.Background = winBrush; Btn21.Background = winBrush;
            }
            if (Btn02.Content.ToString() == symbol && Btn12.Content.ToString() == symbol && Btn22.Content.ToString() == symbol)
            {
                Btn02.Background = winBrush; Btn12.Background = winBrush; Btn22.Background = winBrush;
            }

            if (Btn00.Content.ToString() == symbol && Btn11.Content.ToString() == symbol && Btn22.Content.ToString() == symbol)
            {
                Btn00.Background = winBrush; Btn11.Background = winBrush; Btn22.Background = winBrush;
            }
            if (Btn02.Content.ToString() == symbol && Btn11.Content.ToString() == symbol && Btn20.Content.ToString() == symbol)
            {
                Btn02.Background = winBrush; Btn11.Background = winBrush; Btn20.Background = winBrush;
            }
        }

        private void NewGame_Click(object sender, RoutedEventArgs e)
        {
            NewGame();
        }

        private void NewGame()
        {
            currentPlayer = 'X';
            gameActive = true;
            movesCount = 0;
            StatusText.Text = "Ход игрока 1";
            StatusText.Foreground = Brushes.Black;

            Button[] buttons = { Btn00, Btn01, Btn02, Btn10, Btn11, Btn12, Btn20, Btn21, Btn22 };
            foreach (Button btn in buttons)
            {
                btn.Content = "";
                btn.Background = null;
                btn.Foreground = Brushes.Black;
            }
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            var settingsWindow = new SettingsWindow(symbolX, symbolO);
            if (settingsWindow.ShowDialog() == true)
            {
                symbolX = settingsWindow.SymbolX;
                symbolO = settingsWindow.SymbolO;
                SymbolsInfoText.Text = $"Игрок X: {symbolX}  |  Игрок O: {symbolO}";
                NewGame();
            }
        }

        private void ResetStats_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Сбросить всю статистику?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                totalGames = 0;
                winsX = 0;
                winsO = 0;
                draws = 0;
                UpdateStatsDisplay();
                NewGame();
            }
        }

        private void UpdateStatsDisplay()
        {
            TotalGamesText.Text = totalGames.ToString();
            WinsXText.Text = winsX.ToString();
            WinsOText.Text = winsO.ToString();
            DrawsText.Text = draws.ToString();
        }
    }
}