using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace chess
{
    public class board
    {
        public sbyte[,] pieces = {
            
            {-4, -3, -2, -5, -6, -2, -3,-4},
            {-1, -1, -1, -1, -1, -1, -1, -1},
            {0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0},
            {1, 1, 1, 1, 1, 1, 1, 1},
            {4, 3, 2, 5, 6, 2, 3, 4}
        };
    }
}
