
using System;
using System.Drawing;

namespace Pong
{
    internal class Raquete
    {
        private int _x;
        private int _y;
        private int _largura;
        private int _altura;
        private int _velocidade;

        public int X
        {
            get { return _x; }
            set { _x = value; }
        }

        public int Y
        {
            get { return _y; }
            set { _y = value; }
        }

        public int Largura
        {
            get { return _largura; }
            set
            {
                if (value > 0)
                {
                    _largura = value;
                }
                else
                {
                    throw new Exception(
                        "Largura precisa ser positiva!");
                }
            }
        }

        public int Altura
        {
            get { return _altura; }
            set
            {
                if (value > 0)
                {
                    _altura = value;
                }
                else
                {
                    throw new Exception(
                        "Altura precisa ser positiva!");
                }
            }
        }

        public int Velocidade
        {
            get { return _velocidade; }
            set
            {
                if (value > 0)
                {
                    _velocidade = value;
                }
                else
                {
                    throw new Exception(
                        "Velocidade precisa ser positiva!");
                }
            }
        }

        public Raquete(int x, int y, int largura,
                       int altura, int velocidade)
        {
            this.X = x;
            this.Y = y;
            this.Largura = largura;
            this.Altura = altura;
            this.Velocidade = velocidade;
        }

        public void Subir()
        {
            this.Y -= this.Velocidade;

            if (this.Y < 0)
            {
                this.Y = 0;
            }
        }

        public void Descer(int alturaTela)
        {
            this.Y += this.Velocidade;

            if (this.Y + this.Altura > alturaTela)
            {
                this.Y = alturaTela - this.Altura;
            }
        }

        public void Desenhar(Graphics g)
        {
            g.FillRectangle(Brushes.White,
                this.X, this.Y,
                this.Largura, this.Altura);
        }

        public void Reiniciar(int alturaTela)
        {
            this.Y = (alturaTela - this.Altura) / 2;
        }
    }
}
