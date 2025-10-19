using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FINDSOL
{
    public class Sol
    {
        public int[] xyZero = new int[2];
        public static bool IsParent = true;
        public int[,] Matrice = new int[3, 3];
        public int h = 0;
        public static int level = 0;
        public Sol? Parent { get; set; }


        public Sol() => IsParent = false;

        public Sol SetStaticMatrice(int[,] inputMatrice)
        {
            this.Matrice = (int[,])inputMatrice.Clone();
            this.GetH(); 
            return this;
        }

        public Sol GenerateRandom()
        {
            Random random = new Random();
            int[] ListNumber = { 1, 2, 3, 4, 5, 6, 7, 8, 0 };
            ListNumber = ListNumber.OrderBy(x => random.Next()).ToArray();

            int index = 0;
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    this.Matrice[i, j] = ListNumber[index++];

            this.GetH(); // update xyZero
            return this;
        }

        public void MovesPossible()
        {
            int x = xyZero[0];
            int y = xyZero[1];
            int rows = Matrice.GetLength(0);
            int cols = Matrice.GetLength(1);

            Console.WriteLine("Tiles around 0:");
            if (x - 1 >= 0) Console.WriteLine("Up: " + Matrice[x - 1, y]);
            if (x + 1 < rows) Console.WriteLine("Down: " + Matrice[x + 1, y]);
            if (y - 1 >= 0) Console.WriteLine("Left: " + Matrice[x, y - 1]);
            if (y + 1 < cols) Console.WriteLine("Right: " + Matrice[x, y + 1]);
        }

        public int GetH()
        {
            int h = 0;
            int[,] goal = {
                {1, 2, 3},
                {8, 0, 4},
                {7, 6, 5}
            };

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (this.Matrice[i, j] == goal[i, j])
                        h++;

                    if (this.Matrice[i, j] == 0)
                        this.xyZero = new int[] { i, j };
                }
            }

            this.h = h;
            return h;
        }

        public List<Sol> MovesChildsPossible()
        {
            level++;
            List<Sol> list = new List<Sol>();

            int x = xyZero[0];
            int y = xyZero[1];
            int rows = 3, cols = 3;
            var possibleChildren = new List<Sol>();

            if (x - 1 >= 0) possibleChildren.Add(CreateChild(x, y, x - 1, y));
            if (x + 1 < rows) possibleChildren.Add(CreateChild(x, y, x + 1, y));
            if (y - 1 >= 0) possibleChildren.Add(CreateChild(x, y, x, y - 1));
            if (y + 1 < cols) possibleChildren.Add(CreateChild(x, y, x, y + 1));


            foreach (var child in possibleChildren)
            {
                if (this.Parent == null || !CompareMatrices(child.Matrice, this.Parent.Matrice))
                {
                    list.Add(child);
                }
            }

            return list;
        }

        private Sol CreateChild(int x1, int y1, int x2, int y2)
        {
            int[,] newMatrice = (int[,])Matrice.Clone();
            Swap(newMatrice, x1, y1, x2, y2);
            Sol child = new Sol();
            child.Parent = this;
            child.SetStaticMatrice(newMatrice);
            return child;
        }

        public void print()
        {
            Console.WriteLine("===================");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                    Console.Write(this.Matrice[i, j] + " ");
                Console.WriteLine();
            }
            Console.WriteLine("===================");
        }

        public static int[,] Swap(int[,] matrice, int x1, int y1, int x2, int y2)
        {
            int temp = matrice[x1, y1];
            matrice[x1, y1] = matrice[x2, y2];
            matrice[x2, y2] = temp;
            return matrice;
        }

        public static bool CompareMatrices(int[,] M1, int[,] M2)
        {
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    if (M1[i, j] != M2[i, j])
                        return false;
            return true;
        }
    }

}
