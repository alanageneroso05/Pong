
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Pong
{
    public partial class Form1 : Form
    {
        private Jogo _jogo;
        private bool _espacoPressionado = false;
        private bool _rPressionado = false;

        private System.Windows.Forms.Timer _timerDesenho;

        public Form1()
        {
            InitializeComponent();

            this.ClientSize = new Size(800, 500);

            _jogo = new Jogo(
                this.ClientSize.Width,
                this.ClientSize.Height);

            this.Paint += Form1_Paint;

            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp;

            this.Deactivate += Form1_Deactivate;
            this.Shown += Form1_Shown;
            this.FormClosed += Form1_FormClosed;

            _timerDesenho = new System.Windows.Forms.Timer();

            _timerDesenho.Interval = 16;
            _timerDesenho.Tick += TimerDesenho_Tick;
        }

        private void Form1_Shown(object? sender, EventArgs e)
        {
            _jogo.Iniciar();

            _timerDesenho.Start();
        }

        private void Form1_Paint(object? sender, PaintEventArgs e)
        {
            DesenharLinhaCentral(e.Graphics);

            _jogo.Desenhar(e.Graphics);
        }

        private void DesenharLinhaCentral(Graphics g)
        {
            int centroX = this.ClientSize.Width / 2;

            for (int y = 0; y < this.ClientSize.Height; y += 25)
            {
                g.FillRectangle(Brushes.Gray,
                    centroX - 2, y, 4, 15);
            }
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                if (!_espacoPressionado)
                {
                    _espacoPressionado = true;

                    _jogo.AlternarPausa();
                }
            }
            else if (e.KeyCode == Keys.R)
            {
                if (!_rPressionado)
                {
                    _rPressionado = true;

                    _jogo.ReiniciarPartida();
                }
            }
            else
            {
                _jogo.AtualizarTecla(e.KeyCode, true);
            }
        }

        private void Form1_KeyUp(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                _espacoPressionado = false;
            }
            else if (e.KeyCode == Keys.R)
            {
                _rPressionado = false;
            }
            else
            {
                _jogo.AtualizarTecla(e.KeyCode, false);
            }
        }

        private void TimerDesenho_Tick(object? sender, EventArgs e)
        {
            this.Invalidate();
        }

        private void Form1_Deactivate(object? sender, EventArgs e)
        {
            _espacoPressionado = false;
            _rPressionado = false;

            _jogo.LimparTeclas();
        }

        private void Form1_FormClosed(object? sender, FormClosedEventArgs e)
        {
            _timerDesenho.Stop();
            _timerDesenho.Dispose();

            _jogo.Encerrar();
        }
    }
}
