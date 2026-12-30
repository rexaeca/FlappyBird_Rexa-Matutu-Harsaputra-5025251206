using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FlappyBird
{
    public class Pipa : ObjekGame
    {
        private readonly int _posisiResetX;
        private bool _baruReset;

        public Pipa(PictureBox visual, int kecepatan, int posisiResetX) : base(visual, kecepatan)
        {
            _posisiResetX = posisiResetX;
        }

        public override void Bergerak()
        {
            Visual.Left -= Kecepatan;
            if (Visual.Left < -150)
            {
                Visual.Left = _posisiResetX;
                _baruReset = true;
            }
        }

        public bool KonsumsiPoin()
        {
            if (!_baruReset) return false;
            _baruReset = false;
            return true;
        }

        public override void Reset()
        {
            base.Reset();
            _baruReset = false;
        }
        
    }
}
