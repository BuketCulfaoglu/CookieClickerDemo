using System.Net;
using Timer = System.Windows.Forms.Timer;

namespace CookieClickerFormApp
{
    internal class Game
    {

        public int Cookies { get; private set; }
        public int AutoClickers { get; private set; }

        public event Action<int, int> OnStateChanged;

        private System.Windows.Forms.Timer autoClickTimer;

        public Game()
        {
            Cookies = 0;
            AutoClickers = 0;

            autoClickTimer = new System.Windows.Forms.Timer { Interval = 5000 };
            autoClickTimer.Tick += (s, e) => GenerateAutoClicks();
            autoClickTimer.Start();
        }

        private void GenerateAutoClicks()
        {
            if (AutoClickers > 0)
            {
                Cookies += AutoClickers;
                RaiseStateChanged();
            }
        }

        private void RaiseStateChanged()
        {
            OnStateChanged?.Invoke(Cookies, AutoClickers);
        }

        public void ClickCookie()
        {
            Cookies++;
            RaiseStateChanged();
        }

        public void BuyAutoClicker()
        {
            const int cost = 10;
            if (Cookies >= 10)
            {
                Cookies -= cost;
                AutoClickers++;
                RaiseStateChanged();
            }
        }

        public void ResetGame()
        {
            Cookies = 0;
            AutoClickers = 0;
            RaiseStateChanged();
        }
    }
}
