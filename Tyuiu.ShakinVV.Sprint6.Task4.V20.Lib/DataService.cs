using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.ShakinVV.Sprint6.Task4.V20.Lib;

public class DataService : ISprint6Task4V20
{
    public double[] GetMassFunction(int startValue, int stopValue)
    {
        int count = stopValue - startValue + 1;
        double[] resultArray = new double[count];
        int index = 0;

        for (int x = startValue; x <= stopValue; x++)
        {
            double denominator = 3.0 * x - 1.0;
            double y;

            if (denominator == 0)
            {
                y = 0;
            }
            else
            {
                y = ((Math.Sin(x) - 2.0 * x) / denominator) + Math.Sin(x) - 3.0 * x + 2.0;
            }

            resultArray[index] = Math.Round(y, 2);
            index++;
        }

        return resultArray;
    }
}


