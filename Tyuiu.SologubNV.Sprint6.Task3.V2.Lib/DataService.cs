using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.SologubNV.Sprint6.Task3.V2.Lib
{
    public class DataService : ISprint6Task3V2
    {
        public int[,] Calculate(int[,] matrix)
        {
            int r = matrix.GetUpperBound(0) + 1;
            int c = matrix.GetUpperBound(1) +1;
            int co = 0;
            for (int i = 0; i< r; i++)
            {
                for (int j = 0; j< c; j++)
                {
                    if (matrix[0,j] % 2 ==0)
                    {
                        matrix[0, j] = 0;
                    }
                }
            }
            return matrix;
        }
    }
}
