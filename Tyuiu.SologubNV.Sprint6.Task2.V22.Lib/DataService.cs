using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SologubNV.Sprint6.Task2.V22.Lib
{
    public class DataService : ISprint6Task2V22
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] va;
            int len = (stopValue - startValue) + 1;
            va = new double[len];
            int c = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                if (Math.Cos(x) + x == 0)
                {
                    va[c] = 0;
                    c++;
                }
                else
                {
                    va[c] = Math.Round((2*x-3)/(Math.Cos(x)+x)+5, 2);
                    c++;
                }
            }
            return va;
        }
    }
}
