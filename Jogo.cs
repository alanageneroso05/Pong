
using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace Pong
{
    internal class Jogo
    {
        private Raquete _jogador1;
        private Raquete _jogador2;
        private Bola _bola;

        private int _pontosJogador1 = 0;
        private int _pontosJogador2 = 0;

        private const int PONTOS_VITORIA = 10;

        private bool _pausado = true;
        private bool _partidaIniciada = false;
        private bool _partidaEncerrada = false;

        private int _vencedor = 0;

        private int _larguraTela;
        private int _alturaTela;

        private bool _wPressionado = false;
        private bool _sPressionado = false;
        private bool _cimaPressionado = false;
        private bool _baixoPressionado = false;

        private Thread? _threadJogo;
        private volatile bool _executando = false;

        private readonly object _controle = new object();

        public Jogo(int larguraTela, int alturaTela)
        {
            _larguraTela = larguraTela;
            _alturaTela = alturaTela;

            _jogador1 = new Raquete(20, 200, 15, 100, 6);

            _jogador2 = new Raquete(
                larguraTela - 35, 200, 15, 100, 6);

            _bola = new Bola(390, 240, 20, 5, 4);

            _jogador1.Reiniciar(alturaTela);
            _jogador2.Reiniciar(alturaTela);
            _bola.Reiniciar(larguraTela, alturaTela);
        }

        public void Iniciar()
        {
            if (_executando)
            {
                return;
            }

            _executando = true;

            _threadJogo = new Thread(Executar);

            _threadJogo.IsBackground = true;
            _threadJogo.Name = "Thread do Jogo";

            _threadJogo.Start();
        }

        private void Executar()
        {
            while (_executando)
            {
                lock (_controle)
                {
                    if (!_pausado && !_partidaEncerrada)
                    {
                        MovimentarRaquetes();

                        _bola.Mover();

                        VerificarColisoes();

                        VerificarLimites();
                    }
                }

                Thread.Sleep(16);
            }
        }

        private void MovimentarRaquetes()
        {
            if (_wPressionado)
            {
                _jogador1.Subir();
            }

            if (_sPressionado)
            {
                _jogador1.Descer(_alturaTela);
            }

            if (_cimaPressionado)
            {
                _jogador2.Subir();
            }

            if (_baixoPressionado)
            {
                _jogador2.Descer(_alturaTela);
            }
        }


        private void VerificarColisoes()
        {
            Rectangle areaBola = new Rectangle(
                _bola.X,
                _bola.Y,
                _bola.Diametro,
                _bola.Diametro);

            Rectangle areaJogador1 = new Rectangle(
                _jogador1.X,
                _jogador1.Y,
                _jogador1.Largura,
                _jogador1.Altura);

            Rectangle areaJogador2 = new Rectangle(
                _jogador2.X,
                _jogador2.Y,
                _jogador2.Largura,
                _jogador2.Altura);

            if (areaBola.IntersectsWith(areaJogador1) &&
                _bola.VelocidadeX < 0)
            {
                _bola.X = _jogador1.X + _jogador1.Largura;

                _bola.InverterX();
            }

            if (areaBola.IntersectsWith(areaJogador2) &&
                _bola.VelocidadeX > 0)
            {
                _bola.X = _jogador2.X - _bola.Diametro;

                _bola.InverterX();
            }
        }

        private void VerificarLimites()
        {
            if (_bola.Y <= 0)
            {
                _bola.Y = 0;
                _bola.InverterY();
            }

            if (_bola.Y + _bola.Diametro >= _alturaTela)
            {
                _bola.Y = _alturaTela - _bola.Diametro;
                _bola.InverterY();
            }

            if (_bola.X + _bola.Diametro <= 0)
            {
                _pontosJogador2++;

                ReiniciarPosicoes();

                VerificarVitoria();
            }
            else if (_bola.X >= _larguraTela)
            {
                _pontosJogador1++;

                ReiniciarPosicoes();

                VerificarVitoria();
            }
        }

        private void VerificarVitoria()
        {
            if (_pontosJogador1 >= PONTOS_VITORIA)
            {
                _vencedor = 1;
                _partidaEncerrada = true;
                _pausado = true;
            }
            else if (_pontosJogador2 >= PONTOS_VITORIA)
            {
                _vencedor = 2;
                _partidaEncerrada = true;
                _pausado = true;
            }
        }

        private void ReiniciarPosicoes()
        {
            _bola.Reiniciar(_larguraTela, _alturaTela);

            _jogador1.Reiniciar(_alturaTela);

            _jogador2.Reiniciar(_alturaTela);
        }

        public void AtualizarTecla(Keys tecla, bool pressionada)
        {
            lock (_controle)
            {
                if (tecla == Keys.W)
                {
                    _wPressionado = pressionada;
                }

                if (tecla == Keys.S)
                {
                    _sPressionado = pressionada;
                }

                if (tecla == Keys.Up)
                {
                    _cimaPressionado = pressionada;
                }

                if (tecla == Keys.Down)
                {
                    _baixoPressionado = pressionada;
                }
            }
        }

        public void LimparTeclas()
        {
            lock (_controle)
            {
                _wPressionado = false;
                _sPressionado = false;
                _cimaPressionado = false;
                _baixoPressionado = false;
            }
        }

        private void DesenharPlacar(Graphics g)
        {
            using (Font fontePlacar = new Font(
                "Arial", 36, FontStyle.Bold))
            using (Font fonteJogadores = new Font(
                "Arial", 12, FontStyle.Regular))
            using (StringFormat formato = new StringFormat())
            {
                formato.Alignment = StringAlignment.Center;

                int centroJogador1 = _larguraTela / 4;
                int centroJogador2 = 3 * _larguraTela / 4;

                g.DrawString(
                    "JOGADOR 1",
                    fonteJogadores,
                    Brushes.Gray,
                    centroJogador1,
                    10,
                    formato);

                g.DrawString(
                    "JOGADOR 2",
                    fonteJogadores,
                    Brushes.Gray,
                    centroJogador2,
                    10,
                    formato);

                g.DrawString(
                    _pontosJogador1.ToString(),
                    fontePlacar,
                    Brushes.White,
                    centroJogador1,
                    30,
                    formato);

                g.DrawString(
                    _pontosJogador2.ToString(),
                    fontePlacar,
                    Brushes.White,
                    centroJogador2,
                    30,
                    formato);
            }
        }

        private void DesenharMensagem(Graphics g)
        {
            string titulo;
            string instrucao;

            if (_partidaEncerrada)
            {
                titulo = $"JOGADOR {_vencedor} VENCEU!";
                instrucao = "Pressione R para jogar novamente";
            }
            else if (!_partidaIniciada)
            {
                titulo = "PONG";
                instrucao = "Pressione ESPAÇO para começar";
            }
            else if (_pausado)
            {
                titulo = "JOGO PAUSADO";
                instrucao = "Pressione ESPAÇO para continuar";
            }
            else
            {
                return;
            }

            using (SolidBrush fundo = new SolidBrush(
                Color.FromArgb(185, 0, 0, 0)))
            using (Font fonteTitulo = new Font(
                "Arial", 28, FontStyle.Bold))
            using (Font fonteInstrucao = new Font(
                "Arial", 14))
            using (StringFormat formato = new StringFormat())
            {
                formato.Alignment = StringAlignment.Center;

                g.FillRectangle(
                    fundo, 0, 0,
                    _larguraTela, _alturaTela);

                g.DrawString(
                    titulo,
                    fonteTitulo,
                    Brushes.White,
                    _larguraTela / 2,
                    _alturaTela / 2 - 55,
                    formato);

                g.DrawString(
                    instrucao,
                    fonteInstrucao,
                    Brushes.White,
                    _larguraTela / 2,
                    _alturaTela / 2 + 10,
                    formato);
            }
        }

        public void Desenhar(Graphics g)
        {
            lock (_controle)
            {
                DesenharPlacar(g);

                _jogador1.Desenhar(g);
                _jogador2.Desenhar(g);
                _bola.Desenhar(g);

                DesenharMensagem(g);

                DesenharInstrucoes(g);
            }
        }

        public void Encerrar()
        {
            _executando = false;

            if (_threadJogo != null)
            {
                _threadJogo.Join();
            }
        }

        public void AlternarPausa()
        {
            lock (_controle)
            {
                if (_partidaEncerrada)
                {
                    return;
                }

                _partidaIniciada = true;

                _pausado = !_pausado;
            }
        }

        public void ReiniciarPartida()
        {
            lock (_controle)
            {
                _pontosJogador1 = 0;
                _pontosJogador2 = 0;

                _vencedor = 0;

                _partidaEncerrada = false;
                _partidaIniciada = false;
                _pausado = true;

                _wPressionado = false;
                _sPressionado = false;
                _cimaPressionado = false;
                _baixoPressionado = false;

                ReiniciarPosicoes();

                _bola.VelocidadeX = 5;
                _bola.VelocidadeY = 4;
            }
        }
        private void DesenharInstrucoes(Graphics g)
        {
            using (Font fonte = new Font("Arial", 10))
            using (StringFormat formato = new StringFormat())
            {
                formato.Alignment = StringAlignment.Center;

                g.DrawString(
                    "J1: W / S  |  J2: ↑ / ↓  |  ESPAÇO: Pausa  |  R: Reiniciar",
                    fonte,
                    Brushes.Gray,
                    _larguraTela / 2,
                    _alturaTela - 25,
                    formato);
            }
        }

    }
}
