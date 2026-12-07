using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.ShakinVV.Sprint6.Task1.V10.Lib;

public class DataService : ISprint6Task1V10
{
    public double[] GetMassFunction(int startValue, int stopValue)
    {

        int count = stopValue - startValue + 1;
        double[] resultArray = new double[count];
        int index = 0;


        for (int x = startValue; x <= stopValue; x++)
        {

            double denominator = 3.0 * x + 0.5;
            double y;

            if (denominator == 0)
            {
                y = 0;
            }
            else
            {

                y = Math.Sin(x) + (2.0 / denominator) - (2.0 * Math.Cos(x) * 2.0 * x);
            }

            resultArray[index] = Math.Round(y, 2);
            index++;
        }

        return resultArray;
    }
}

