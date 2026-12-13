
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PingPong
{
    public partial class PingPong : Form
    {
        private int speedVertical = 10;
        private int speedHorizontal = 10;
        private int score = 0;

        private Image backgroundImage;
        private Image ballImage;
        private Image panelImage;

        private Size ballSize;
        private Size panelSize;

        private float ballX = 40;
        private float ballY = 50;
        private float panelX;

        private RectangleF ballRectangle;
        private RectangleF panelRectangle;

        private bool gameOver = false;

        public PingPong()
        {
            InitializeComponent();

            this.DoubleBuffered = true;

            this.SetStyle(
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw,
                true);

            this.UpdateStyles();

            Cursor.Hide();

            backgroundImage = background.BackgroundImage;
            ballImage = gameBall.BackgroundImage;
            panelImage = gamePanel.BackgroundImage;
            ballSize = gameBall.Size;
            panelSize = gamePanel.Size;

            //Configure the game window.
            this.FormBorderStyle = FormBorderStyle.SizableToolWindow;
            this.TopMost = false;
            this.KeyPreview = true;

            //Remove old visual controls.
            background.Visible = false;
            gameBall.Visible = false;
            gamePanel.Visible = false;
            loose.Visible = false;
            result.Visible = false;

            //Initialize ball position.
            ballX = 40;
            ballY = 50;

            //Initialize paddle position.
            panelX = (ClientSize.Width - panelImage.Width) / 2f;

            //Initialize drawing rectangles.
            ballRectangle = new RectangleF(ballX, ballY, ballSize.Width, ballSize.Height);
            panelRectangle = new RectangleF(panelX, ClientSize.Height - ClientSize.Height / 10f, panelSize.Width, panelSize.Height);

            timer.Enabled = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics graphics = e.Graphics;

            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;

            graphics.DrawImage(
                backgroundImage,
                ClientRectangle);

            graphics.DrawImage(
                panelImage,
                panelRectangle);

            graphics.DrawImage(
                ballImage,
                ballRectangle);

            using (Font scoreFont = new Font("Arial", 14, FontStyle.Bold))
            {
                graphics.DrawString("Score: " + score, scoreFont, Brushes.White, 10, 10);
            }

            if (gameOver) {
                using (Font looseFont = new Font("Arial", 24, FontStyle.Bold))
                using (Font restartFont = new Font("Arial", 12, FontStyle.Bold))
                {
                    string looseMessage = "GAME OVER";
                    string restartMessage = "Press R to restart";

                    SizeF looseSize = graphics.MeasureString(looseMessage, looseFont);
                    SizeF restartSize = graphics.MeasureString(restartMessage, restartFont);

                    float looseX = (ClientSize.Width - looseSize.Width) / 2f;
                    float looseY = (ClientSize.Height - looseSize.Height) / 2f;

                    graphics.DrawString(looseMessage, looseFont, Brushes.Red, looseX, looseY);
                    graphics.DrawString(restartMessage, restartFont, Brushes.White, (ClientSize.Width - restartSize.Width) / 2f, looseY + looseSize.Height + 10);
                }
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }

            if (e.KeyCode == Keys.R)
            {
                ballX = 40;
                ballY = 50;
                speedHorizontal = 6;
                speedVertical = 6;
                score = 0;

                gameOver = false;

                panelX = (ClientSize.Width - panelImage.Width) / 2f;
                panelRectangle.X = panelX;

                ballRectangle.X = ballX;
                ballRectangle.Y = ballY;

                loose.Visible = false;
                timer.Enabled = true;

                Invalidate();
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            panelX = e.X - (panelImage.Width / 2f);

            //Keep paddle inside the game area.
            panelX = Math.Max(0, Math.Min(panelX, ClientSize.Width - panelImage.Width));
            panelRectangle.X = panelX;
            Invalidate();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            if (gameOver)
                return;

            //Set paddle position using mouse cursor.
            panelX = PointToClient(Cursor.Position).X - (panelSize.Width / 2f);
            panelX = Math.Max(0, Math.Min(panelX, ClientSize.Width - panelSize.Width));
            panelRectangle.X = panelX;

            //Move ball.
            ballX += speedHorizontal;
            ballY += speedVertical;

            ballRectangle.X = ballX;
            ballRectangle.Y = ballY;

            //Left wall collision.
            if (ballX <= 0)
            {
                ballX = 0;
                speedHorizontal = Math.Abs(speedHorizontal);
            }

            //Right wall collision.
            if (ballX + ballSize.Width >= ClientSize.Width)
            {
                ballX = ClientSize.Width - ballSize.Width;
                speedHorizontal = -Math.Abs(speedHorizontal);
            }

            //Top wall collision.
            if (ballY <= 0)
            {
                ballY = 0;
                speedVertical = Math.Abs(speedVertical);
            }

            //Bottom collision.
            if (ballRectangle.Bottom >= ClientSize.Height)
            {
                gameOver = true;
                loose.Visible = false;
                timer.Enabled = false;
            }

            ballRectangle.X = ballX;
            ballRectangle.Y = ballY;

            //Paddle collision.
            if (speedVertical > 0 &&
                ballRectangle.Bottom >= panelRectangle.Top &&
                ballRectangle.Top < panelRectangle.Top &&
                ballRectangle.Right > panelRectangle.Left &&
                ballRectangle.Left < panelRectangle.Right) {

                //Position ball directly above paddle.
                ballY = panelRectangle.Top - ballSize.Height;

                //Bounce ball upwards.
                speedVertical = -Math.Abs(speedVertical);

                //Increase speed.
                speedVertical -= 1;

                if (speedHorizontal > 0)
                    speedHorizontal++;
                else
                    speedHorizontal--;

                //Update ball position.
                ballRectangle.Y = ballY;

                score++;
            }

            Invalidate();
        }
    }
}