using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.ShakinVV.Sprint6.Task2.V18.Lib
{
    public class DataService : ISprint6Task2V18
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] resultArray = new double[count];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 4.0 * x - 0.5;
                double y;

                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    y = (3.0 * Math.Cos(x) / denominator) + Math.Sin(x) - 5.0 * x - 2.0;
                }

                resultArray[index] = Math.Round(y, 2);
                index++;
            }

            return resultArray;
        }
    }
}