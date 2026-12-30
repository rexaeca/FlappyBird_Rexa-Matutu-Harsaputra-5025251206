using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FlappyBird
{
    public abstract class ObjekGame
    {
        private int _kecepatan;
        protected readonly int AwalX;
        protected readonly int AwalY;
        protected PictureBox Visual { get; }

        public int Kecepatan
        {
            get => _kecepatan;
            set => _kecepatan = value < 0 ? 0 : value;
        }

        public Rectangle Batas => Visual.Bounds;
        public int PosisiY => Visual.Top;
        protected ObjekGame (PictureBox visual, int kecepatan)
        {
            Visual = visual;
            AwalX = visual.Left;
            AwalY = visual.Top;
            Kecepatan = kecepatan;
        }

        public abstract void Bergerak();

        public bool Menabrak(ObjekGame lain) => Batas.IntersectsWith(lain.Batas);
        public bool Menabrak(Rectangle area) => Batas.IntersectsWith(area);

        public virtual void Reset()
        {
            Visual.Left = AwalX;
            Visual.Top = AwalY;
        }

    }
}
