using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.ShakinVV.Sprint6.Task3.V20.Lib;

public class DataService : ISprint6Task3V20
{
   
   public int[,] Calculate(int[,] matrix)
   {
            int[,] result = new int[5, 5];

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    result[i, j] = matrix[i, j];
                }
            }

            for (int j = 0; j < 5; j++)
            {
                if (result[4, j] % 2 == 0)
                {
                    result[4, j] = 0;
                }
            }

            return result;
   }
    
}

