namespace Tyuiu.ShakinVV.Sprint6.Task1.V10.Lib;

public class DataService
{

    public double Calculate(double x)
    {
        double denominator = 3.0 * x + 0.5;

        if (denominator == 0)
        {
            return 0;
        }

        double result = Math.Sin(x) + (2.0 / denominator) - (2.0 * Math.Cos(x) * 2.0 * x);

        return Math.Round(result, 2);
    }
}
