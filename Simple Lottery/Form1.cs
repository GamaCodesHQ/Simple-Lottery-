namespace Simple_Lottery
{
    public partial class Form1 : Form
    {
        // Class-level variables
        private int attempts = 0;
        private const int MaxAttempts = 3;
        private int winningNumber;
        public Form1()
        {
            InitializeComponent();
            InitializeGame();
        }
        private void InitializeGame()
        {
            Random rnd = new Random();
            winningNumber = rnd.Next(1, 21); // Generates 1-20
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            try
            {
                int userNumber = int.Parse(txtLuckyNumber.Text);

                if (userNumber < 1 || userNumber > 20)
                {
                    MessageBox.Show("Please enter a number between 1 and 20.");
                    return;
                }

                attempts++;

                if (userNumber == winningNumber)
                {
                    lblResult.Text = "Jackpot Winner!";
                    btnPlay.Enabled = false;
                }
                else
                {
                    if (attempts >= MaxAttempts)
                    {
                        lblResult.Text = $"Game Over! The number was {winningNumber}.";
                        btnPlay.Enabled = false;
                    }
                    else
                    {
                        lblResult.Text = "Please Try Again!";
                        txtLuckyNumber.Clear();
                        txtLuckyNumber.Focus();
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid input! Please enter a whole number.");
            }
        }
    }
}
