using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.SologubNV.Sprint6.Task1.V27.Lib
{
    public class DataService : ISprint6Task1V27
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] va;
            int len = (stopValue - startValue) + 1;
            va = new double[len];
            double y;
            int c = 0;
            for (int x = startValue; x < stopValue; x++)
            {
                if (2 * x - 2 == 0)
                {
                    va[c] = 0;
                    c++;
                }
                else
                {
                    va[c] = Math.Round(4 - 2 * x + (2 + Math.Cos(x)) / (2 * x - 2),2);
                    c++;
                }
            }
            return va;
        }
    }
}
