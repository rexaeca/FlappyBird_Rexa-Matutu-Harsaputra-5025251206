using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FlappyBird
{
    public class Koin : ObjekGame
        {
        private static readonly Random _rng = new Random();
        private readonly int _posisiResetX;
        private readonly int _batasAtasY;
        private readonly int _batasBawahY;
        private int _tengahY;
        private double _fase;

        public int NilaiBonus { get; }

        public Koin(PictureBox visual, int kecepatan, int posisiResetX, int nilaiBonus = 5, int batasAtasY = 80, int batasBawahY =  360) : base(visual, kecepatan)
        {
            _posisiResetX = posisiResetX;
            NilaiBonus = nilaiBonus < 1? 1 : nilaiBonus;
            _batasAtasY = batasAtasY;
            _batasBawahY = batasBawahY;
            _tengahY = visual.Top;
        }

        public override void Bergerak()
        {
            Visual.Left  -= Kecepatan;
            _fase += 0.25;
            Visual.Top = _tengahY + (int)(Math.Sin(_fase) * 15);
            if(Visual.Left < -100)
            {
                Respawn();
            }
        }

        public void Respawn()
        {
            Visual.Left = _posisiResetX + _rng.Next(0, 200);
            _tengahY = _rng.Next(_batasAtasY, _batasBawahY);
            Visual.Top = _tengahY;
            _fase = 0;
        }

        public override void Reset()
        {
            base.Reset();
            _tengahY = AwalY;
            _fase = 0;
        }
    }
}
