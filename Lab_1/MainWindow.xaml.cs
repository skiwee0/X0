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

        public MainWindow()
        {
            InitializeComponent();
            NewGame();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;

            if (button.Content.ToString() != "" || !gameActive)
                return;

            button.Content = currentPlayer.ToString();

            if (currentPlayer == 'X')
                button.Foreground = Brushes.Red;
            else
                button.Foreground = Brushes.Blue;

            movesCount++;

            if (CheckWinByButtons(currentPlayer))
            {
                StatusText.Text = $"Победил игрок {currentPlayer}!";
                StatusText.Foreground = Brushes.Green;
                gameActive = false;
                HighlightWinningLine(currentPlayer);
                return;
            }

            if (movesCount >= 9)
            {
                StatusText.Text = "Игра окончена - ничья!";
                StatusText.Foreground = Brushes.Gray;
                gameActive = false;
                return;
            }

            currentPlayer = (currentPlayer == 'X') ? 'O' : 'X';
            StatusText.Text = $"Ход игрока: {currentPlayer}";
            StatusText.Foreground = Brushes.Black;
        }

        private bool CheckWinByButtons(char player)
        {
            string p = player.ToString();

            if (Btn00.Content.ToString() == p && Btn01.Content.ToString() == p && Btn02.Content.ToString() == p)
                return true;
            if (Btn10.Content.ToString() == p && Btn11.Content.ToString() == p && Btn12.Content.ToString() == p)
                return true;
            if (Btn20.Content.ToString() == p && Btn21.Content.ToString() == p && Btn22.Content.ToString() == p)
                return true;

            if (Btn00.Content.ToString() == p && Btn10.Content.ToString() == p && Btn20.Content.ToString() == p)
                return true;
            if (Btn01.Content.ToString() == p && Btn11.Content.ToString() == p && Btn21.Content.ToString() == p)
                return true;
            if (Btn02.Content.ToString() == p && Btn12.Content.ToString() == p && Btn22.Content.ToString() == p)
                return true;

            if (Btn00.Content.ToString() == p && Btn11.Content.ToString() == p && Btn22.Content.ToString() == p)
                return true;
            if (Btn02.Content.ToString() == p && Btn11.Content.ToString() == p && Btn20.Content.ToString() == p)
                return true;

            return false;
        }

        private void HighlightWinningLine(char player)
        {
            Brush winBrush = Brushes.LightGreen;
            string p = player.ToString();

            if (Btn00.Content.ToString() == p && Btn01.Content.ToString() == p && Btn02.Content.ToString() == p)
            {
                Btn00.Background = winBrush; Btn01.Background = winBrush; Btn02.Background = winBrush;
            }
            if (Btn10.Content.ToString() == p && Btn11.Content.ToString() == p && Btn12.Content.ToString() == p)
            {
                Btn10.Background = winBrush; Btn11.Background = winBrush; Btn12.Background = winBrush;
            }
            if (Btn20.Content.ToString() == p && Btn21.Content.ToString() == p && Btn22.Content.ToString() == p)
            {
                Btn20.Background = winBrush; Btn21.Background = winBrush; Btn22.Background = winBrush;
            }

            if (Btn00.Content.ToString() == p && Btn10.Content.ToString() == p && Btn20.Content.ToString() == p)
            {
                Btn00.Background = winBrush; Btn10.Background = winBrush; Btn20.Background = winBrush;
            }
            if (Btn01.Content.ToString() == p && Btn11.Content.ToString() == p && Btn21.Content.ToString() == p)
            {
                Btn01.Background = winBrush; Btn11.Background = winBrush; Btn21.Background = winBrush;
            }
            if (Btn02.Content.ToString() == p && Btn12.Content.ToString() == p && Btn22.Content.ToString() == p)
            {
                Btn02.Background = winBrush; Btn12.Background = winBrush; Btn22.Background = winBrush;
            }

            if (Btn00.Content.ToString() == p && Btn11.Content.ToString() == p && Btn22.Content.ToString() == p)
            {
                Btn00.Background = winBrush; Btn11.Background = winBrush; Btn22.Background = winBrush;
            }
            if (Btn02.Content.ToString() == p && Btn11.Content.ToString() == p && Btn20.Content.ToString() == p)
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
            StatusText.Text = "Ход игрока: X";
            StatusText.Foreground = Brushes.Black;

            Button[] buttons = { Btn00, Btn01, Btn02, Btn10, Btn11, Btn12, Btn20, Btn21, Btn22 };
            foreach (Button btn in buttons)
            {
                btn.Content = "";
                btn.Background = null;
                btn.Foreground = Brushes.Black;
            }
        }
    }
}