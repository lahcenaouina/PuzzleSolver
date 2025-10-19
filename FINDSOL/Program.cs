using System;
using System.Collections.Generic;
using System.Linq;

namespace FINDSOL
{

    class Program
    {
        protected static void recFunctionCalculateP(Sol M)
        {
            Sol BestCaseSol = M;
            int bestH = M.GetH();
            if (bestH == 9)
            {
                return;
            }

            foreach (Sol i in M.MovesChildsPossible())
            {
                int currentH = i.GetH();
                i.print();
                Console.WriteLine("h = " + currentH);

                if (currentH > bestH)
                {
                    bestH = currentH;
                    BestCaseSol = i;
                    Console.WriteLine($"Better move found at level {Sol.level}:");
                    BestCaseSol.print();
                    Console.WriteLine("New best h = " + bestH);
                }
            }

            if (bestH == 9)
            {
                Console.WriteLine("HEY FOUND!");
                BestCaseSol.print();
                return;
            }

            if (bestH == M.GetH())
            {
                Console.WriteLine("⚠️ Stuck in local maximum!");
                BestCaseSol.print();
                return;
            }

            recFunctionCalculateP(BestCaseSol);
        }

        public static void Main(string[] args)
        {
            Sol M = new Sol();
            M.SetStaticMatrice(new int[,]
            {
                { 1, 3,  4},
                { 8, 2, 0 },
                { 7, 6, 5 }
            }).print();

            Console.WriteLine("Initial h = " + M.GetH());
            recFunctionCalculateP(M);
        }
    }
}
