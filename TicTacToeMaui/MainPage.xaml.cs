using System;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Plugin.Maui.Audio;

namespace TicTacToeMaui

{
    public partial class MainPage : ContentPage
    {
        private IAudioPlayer _player;
        private string currentPlayer;
        private string[,] board;
        private bool gameEnded;
        public MainPage()
        {
            InitializeComponent();
            StartNewGame();
        }

        private void StartNewGame()
        {
            currentPlayer = "🌏";
            board = new string[3, 3];
            gameEnded = false;
            statusLabel.Text = "Player 🌏's Turn";
            ResetButtons();
            AnimateTitle();
        }

        private void ResetButtons()
        {
            btn1.Text = btn2.Text = btn3.Text = "";
            btn4.Text = btn5.Text = btn6.Text = "";
            btn7.Text = btn8.Text = btn9.Text = "";
            btn1.IsEnabled = btn2.IsEnabled = btn3.IsEnabled = true;
            btn4.IsEnabled = btn5.IsEnabled = btn6.IsEnabled = true;
            btn7.IsEnabled = btn8.IsEnabled = btn9.IsEnabled = true;
        }

        private async void OnButtonClick(object sender, EventArgs e)
        {
            if (_player == null)
            {
                var audioManager = AudioManager.Current;
                var audioFile = await FileSystem.OpenAppPackageFileAsync("spaceshipwhoosh.mp3");
                _player = audioManager.CreatePlayer(audioFile);
            }

            _player.Play();

            if (gameEnded) return;

            var button = (Button)sender;
            int row = Grid.GetRow(button);
            int col = Grid.GetColumn(button);

            if (string.IsNullOrEmpty(board[row, col]))
                {
                    board[row, col] = currentPlayer;
                    button.Text = currentPlayer;

                    if (CheckForWinner())
                    {
                        statusLabel.Text = $"Player {currentPlayer} wins!";
                        AnimateStatusLabel();
                        gameEnded = true;
                        DisableAllButtons();
                    }
                    else if (CheckForDraw())
                    {
                        statusLabel.Text = "It's a draw!";
                        gameEnded = true;
                    }
                    else
                    {
                        SwitchPlayer();
                    }
                }
        }

        private void SwitchPlayer()
        {
            currentPlayer = currentPlayer == "🌏" ? "🌙" : "🌏";
            statusLabel.Text = $"Player {currentPlayer}'s turn!";
        }

        private bool CheckForWinner()
        {
            //Check rows, columns, and diagonals for a win
            for (int i = 0; i < 3; i++)
            {
                if (!string.IsNullOrEmpty(board[i, 0]) && board[i, 0] == board[i, 1] && board[i, 1] == board[i, 2])
                    return true;
                if (!string.IsNullOrEmpty(board[0, i]) && board[0, i] == board[1, i] && board[1, i] == board[2, i])
                    return true;
            }
            if (!string.IsNullOrEmpty(board[0, 0]) && board[0, 0] == board[1, 1] && board[1, 1] == board[2, 2])
                return true;
            if (!string.IsNullOrEmpty(board[0, 2]) && board[0, 2] == board[1, 1] && board[1, 1] == board[2, 0])
                return true;

            return false;
        }

        private bool CheckForDraw()
        {
            foreach (var cell in board)
            {
                if (string.IsNullOrEmpty(cell))
                    return false;
            }
            return true;
        }

        private void DisableAllButtons()
        {
            btn1.IsEnabled = btn2.IsEnabled = btn3.IsEnabled = false;
            btn4.IsEnabled = btn5.IsEnabled = btn6.IsEnabled = false;
            btn7.IsEnabled = btn8.IsEnabled = btn9.IsEnabled = false;
        }
        
        private void OnRestartClick(object sender, EventArgs e)
        {
            StartNewGame();
        }

        async void AnimateTitle()
        {
            await Task.WhenAll(
                SpaceTitle.FadeTo(0.5, 1000),
                SpaceTitle.ScaleTo(1.5, 1000),
                SpaceTitle.RotateTo(180, 1000)
            );

            // Reverse the animations
            await Task.WhenAll(
                SpaceTitle.FadeTo(1, 1000),
                SpaceTitle.ScaleTo(1, 1000),
                SpaceTitle.RotateTo(360, 1000)
            );
        }

        private void AnimateStatusLabel()
        {
            var blackToYellow = new Animation(v => statusLabel.TextColor = Color.FromRgba(v, v, 0, 1), 0, 1);
            var yellowToWhite = new Animation(v => statusLabel.TextColor = Color.FromRgba(1, 1, v, 1), 0, 1);
            var whiteToBlack = new Animation(v => statusLabel.TextColor = Color.FromRgba(1 - v, 1 - v, 1 - v, 1), 0, 1);

            var parentAnimation = new Animation();
            parentAnimation.Add(0, 0.33, blackToYellow);
            parentAnimation.Add(0.33, .66, yellowToWhite);
            parentAnimation.Add(.66, 1, whiteToBlack);

            parentAnimation.Commit(this, "TextColorAnimation", length:3000, repeat: () => false);

        }
    }
}
