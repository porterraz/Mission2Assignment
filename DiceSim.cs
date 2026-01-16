using System;
using System.Collections.Generic;
using System.Text;

namespace Mission2Assignment
{
    internal class DiceSim
    {
        public int[] SimRolls(int numRolls)
        {
            int[] rollTotals = new int[13];
            Random rnd = new Random();

            for (int i = 0; i < numRolls; i++)
            {
                int die1 = rnd.Next(1, 7);
                int die2 = rnd.Next(1, 7);
                int total = die1 + die2;

                rollTotals[total]++;
            }
            return rollTotals;
        }
    }
}
