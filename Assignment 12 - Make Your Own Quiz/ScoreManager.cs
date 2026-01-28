using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace Assignment_12___Make_Your_Own_Quiz
{
    internal class ScoreManager
    {
        public static int score = 0;
        public static Stopwatch GameTimer = new Stopwatch();
        public static void ResetAll() 
        {
            score = 0;
            GameTimer.Reset();
        }
    }
}