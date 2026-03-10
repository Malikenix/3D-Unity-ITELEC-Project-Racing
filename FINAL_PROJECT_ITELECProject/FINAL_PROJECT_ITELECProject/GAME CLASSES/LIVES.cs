using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FINAL_PROJECT_Gonato_Buenbrazo
{
    internal class LIVES : GAME
    {

        public void LivesCount(int maxLives, int remainingLives) // PLAYER LIVES..
        {
            MaxLives = maxLives;
            RemainingLives = remainingLives;
        }
    }
}
