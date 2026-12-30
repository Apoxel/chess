using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.X86;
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
        public byte[,] cords = {

            {18, 28, 38, 48, 58, 68, 78, 88}, // XY şeklinde dizilim var, X -> A, B vs karşılık geliyor; Y -> 1,2 vs karşılık geliyor, ornek "75" = "G5"
            {17, 27, 37, 47, 57, 67, 77, 87},
            {16, 26, 36, 46, 56, 66, 76, 86},
            {15, 25, 35, 45, 55, 65, 75, 85},
            {14, 24, 34, 44, 54, 64, 74, 84},
            {13, 23, 33, 43, 53, 63, 73, 83},
            {12, 22, 32, 42, 52, 62, 72, 82},
            {11, 21, 31,41 ,51 ,61 ,71 ,81}

        };
        public void find(byte cord)
        {
            bool control = false;
            while (control == false)
            {
                for (byte i = 1; i == 8; i++)
                {
                    for (byte j = 1; j == 8; j++)
                    { 
                        if((Convert.ToUInt16(i.ToString() + j.ToString())) == cord)
                        {
                            MessageBox.Show("başarı " + i.ToString() + " <-- i, j --> "+ j.ToString());
                            control = true;
                        }
                    }
                }
            }

        }

        public void findPos(byte cord)
        {

            

        }

        public void possiblePos(sbyte pieceType, byte cord)
        {
            sbyte[,] possibles = { };

        
        }
    }
}
