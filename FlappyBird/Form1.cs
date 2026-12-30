using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FlappyBird
{
    public partial class Form1 : Form
    {
        private readonly Burung _burung;
        private readonly Pipa _pipaBawah;
        private readonly Pipa _pipaAtas;
        private readonly Koin _koin;
        private readonly List<ObjekGame> _semuaObjek;
        private readonly ManajerSkor _manajerSkor;
        private bool _gameOver;

        public Form1()
        {
            InitializeComponent();
            _manajerSkor = new ManajerSkor(kecepatanAwal: 8, kecepatanMaks: 20);
            _burung = new Burung(Bird, 12);
            _pipaBawah = new Pipa(pipeBottom, _manajerSkor.KecepatanRintangan, 800);
            _pipaAtas = new Pipa(pipeTop, _manajerSkor.KecepatanRintangan, 950);
            _koin = new Koin(Coin, _manajerSkor.KecepatanRintangan, 850, nilaiBonus: 5);

            _semuaObjek = new List<ObjekGame> { _burung, _pipaBawah, _pipaAtas, _koin };
            PerbaruiTampilanSkor();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void pictureBox2_click(object sender, EventArgs e) { }

        private void gameTimerEvent(object sender, EventArgs e)
        {
            foreach (ObjekGame obj in _semuaObjek)
            {
                obj.Bergerak();
            }

            if (_pipaBawah.KonsumsiPoin()) _manajerSkor.TambahSkor(1);
            if(_pipaAtas.KonsumsiPoin()) _manajerSkor.TambahSkor(1);

            if (_burung.Menabrak(_koin))
            {
                _manajerSkor.TambahSkor(_koin.NilaiBonus);
                _koin.Respawn();
            }

            PerbaruiKecepatanLevel();
            PerbaruiTampilanSkor();

            if(_burung.Menabrak (_pipaBawah) || _burung.Menabrak(_pipaAtas) || _burung.Menabrak(ground.Bounds) || _burung.PosisiY < -25)
            {
                EndGame();
            }
        }

        private void gamekeyisdown(object sender, KeyEventArgs e)
        {
            if (!_gameOver && e.KeyCode == Keys.Space)
            {
                _burung.lompat();
            } else if (_gameOver && e.KeyCode == Keys.R)
            {
                MulaiUlang();
            }
        }

        private void gamekeyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space) _burung.Jatuh();
        }

        private void PerbaruiKecepatanLevel()
        {
            int kecepatan = _manajerSkor.KecepatanRintangan;
            _pipaBawah.Kecepatan = kecepatan;
            _pipaAtas.Kecepatan = kecepatan;
            _koin.Kecepatan = kecepatan;
        }

        private void PerbaruiTampilanSkor()
        {
            scoreText.Text = $"Score: {_manajerSkor.Skor} | Level: {_manajerSkor.Level} | Best: {_manajerSkor.HighScore}";
        }

        private void EndGame()
        {
            gameTimer.Stop();
            _gameOver = true;
            scoreText.Text = $"Score: {_manajerSkor.Skor} | Level: {_manajerSkor.Level} | Best: {_manajerSkor.HighScore} | Game Over! (R: Ulang)";

        }

        private void MulaiUlang()
        {
            _manajerSkor.ResetSkor();
            foreach (ObjekGame obj in _semuaObjek)
            {
                obj.Reset();
            }
            PerbaruiKecepatanLevel();
            _gameOver = false;
            PerbaruiTampilanSkor();
            gameTimer.Start();
        }
    }
}
