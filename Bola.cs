
using System;
using System.Drawing;

namespace Pong
{
    internal class Bola
    {
        private int _x;
        private int _y;
        private int _diametro;
        private int _velocidadeX;
        private int _velocidadeY;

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

        public int Diametro
        {
            get { return _diametro; }
            set
            {
                if (value > 0)
                {
                    _diametro = value;
                }
                else
                {
                    throw new Exception(
                        "Diametro precisa ser positivo!");
                }
            }
        }

        public int VelocidadeX
        {
            get { return _velocidadeX; }
            set { _velocidadeX = value; }
        }

        public int VelocidadeY
        {
            get { return _velocidadeY; }
            set { _velocidadeY = value; }
        }

        public Bola(int x, int y, int diametro,
                    int velocidadeX, int velocidadeY)
        {
            this.X = x;
            this.Y = y;
            this.Diametro = diametro;
            this.VelocidadeX = velocidadeX;
            this.VelocidadeY = velocidadeY;
        }

        public void Mover()
        {
            this.X += this.VelocidadeX;
            this.Y += this.VelocidadeY;
        }

        public void InverterX()
        {
            this.VelocidadeX = -this.VelocidadeX;
        }

        public void InverterY()
        {
            this.VelocidadeY = -this.VelocidadeY;
        }

        public void Desenhar(Graphics g)
        {
            g.FillEllipse(Brushes.White,
                this.X, this.Y,
                this.Diametro, this.Diametro);
        }

        public void Reiniciar(int larguraTela,
                              int alturaTela)
        {
            this.X = (larguraTela - this.Diametro) / 2;
            this.Y = (alturaTela - this.Diametro) / 2;
        }
    }
}
