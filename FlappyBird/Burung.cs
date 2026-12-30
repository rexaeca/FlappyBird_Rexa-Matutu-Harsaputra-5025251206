using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FlappyBird
{
    public class Burung : ObjekGame
    {
        private int _gravitasi;

        public Burung(PictureBox visual, int kecepatan) : base(visual, kecepatan)
        {
            _gravitasi = Kecepatan;
        }

        public void lompat() => _gravitasi = -Kecepatan;
        public void Jatuh() => _gravitasi = Kecepatan;

        public override void Bergerak()
        {
            Visual.Top += _gravitasi;
        }
        public override void Reset()
        {
            base.Reset();
            _gravitasi = Kecepatan;
        }
    }
}
