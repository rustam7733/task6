namespace task6.Models
{
    public class TicTacToe
    {
        public string[] GameBoard { get; set; } = new string[9];
        public string CurrentPlayer { get; set; } = "X";
        public bool GameOver = false;
        public string Winner { get; set; } = "";


        private int[][] WinPatterns = 
        [
            [0,1,2], [3,4,5], [6,7,8],
            [0,3,6], [2,5,8], [1,4,7],
            [0,4,8], [2,4,6]
        ];
        public string Winer { get; set; } = "";

        public void MakeMove(int index)
        {
            if (GameOver || !string.IsNullOrEmpty(GameBoard[index]))
                return;

            GameBoard[index] = CurrentPlayer;
            CheckWinner();

            if (!GameOver)
                CurrentPlayer = CurrentPlayer == "X" ? "O" : "X";
        }

        private void CheckWinner()
        {
            foreach (var combo in WinPatterns)
            {
                if (!string.IsNullOrEmpty(GameBoard[combo[0]]) &&
                    GameBoard[combo[0]] == GameBoard[combo[1]] &&
                    GameBoard[combo[1]] == GameBoard[combo[2]])
                {
                    Winner = GameBoard[combo[0]];
                    GameOver = true;
                    return;
                }
            }

            if (GameBoard.All(x => !string.IsNullOrEmpty(x)))
            {
                GameOver = true;
                Winner = "Draw";
            }
        }
    }
}
