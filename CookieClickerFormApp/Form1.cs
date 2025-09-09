namespace CookieClickerFormApp
{
    public partial class Form1 : Form
    {
        private Game game;

        public Form1()
        {
            InitializeComponent();
            SetupUI();

            game = new Game();
            game.OnStateChanged += UpdateUI;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void SetupUI()
        {
            this.Text = "Cookie Clicker (event driven)";
            btnBuyAutoClicker.Enabled = false;

            btnCookie.Click += (s, e) => game.ClickCookie();
            btnBuyAutoClicker.Click += (s, e) => game.BuyAutoClicker();
            btnReset.Click += (s, e) => game.ResetGame();
        }

        private void UpdateUI(int cookies, int autoClickers)
        {
            lblCookieCount.Text = cookies.ToString();
            lblAutoClickers.Text = autoClickers.ToString();

            btnBuyAutoClicker.Enabled = cookies >= 10;
        }

        private void btnCookie_Click(object sender, EventArgs e)
        {
            // game.ClickCookie();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            // game.ResetGame();
        }

        private void btnBuyAutoClicker_Click(object sender, EventArgs e)
        {
            // game.BuyAutoClicker();
        }
    }
}