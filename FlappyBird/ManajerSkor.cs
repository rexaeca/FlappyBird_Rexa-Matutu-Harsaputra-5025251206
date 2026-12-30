using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlappyBird
{
    public class ManajerSkor
    {
        private readonly string _filePath;
        private readonly int _kecepatanAwal;
        private readonly int _kecepatanMaks;

        public int  Skor { get; private set; }
        public int HighScore { get; private set; }
        public int Level => (Skor / 10) + 1;
        public int KecepatanRintangan => Math.Min(_kecepatanAwal + (Level - 1) * 2, _kecepatanMaks);

        public ManajerSkor(int kecepatanAwal = 0, int kecepatanMaks = 20, string namaFile = "highscore.txt")
        {
            _kecepatanAwal = kecepatanAwal;
            _kecepatanMaks = kecepatanMaks;
            _filePath = Path.Combine(AppContext.BaseDirectory, namaFile);
            HighScore = MuatHighScore();
        }

        public void TambahSkor(int poin)
        {
            if (poin <= 0) return;
            Skor += poin;
            if (Skor > HighScore)
            {
                HighScore = Skor;
                SimpanHighScore();
            }
        }
        public void ResetSkor()
        {
            Skor = 0;
        }

        private int MuatHighScore()
        {
            try
            {
                if (!File.Exists(_filePath)) return 0;
                return int.TryParse(File.ReadAllText(_filePath), out int nilai) ? nilai : 0;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return 0;
            }
        }

        private void SimpanHighScore()
        {
            try
            {
            File.WriteAllText(_filePath, HighScore.ToString());
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                
            }
        }
    }
}
