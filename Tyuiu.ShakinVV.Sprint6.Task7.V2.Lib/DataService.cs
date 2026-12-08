using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.ShakinVV.Sprint6.Task7.V2.Lib
{
    public class DataService : ISprint6Task7V2
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            int rows = lines.Length;
            string[] firstLine = lines[0].Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            int cols = firstLine.Length;

            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string[] temp = lines[i].Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = int.Parse(temp[j]);
                }
            }

            return matrix;
        }

        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[,] result = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = matrix[i, j];
                }
            }

            if (rows > 1)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (result[1, j] % 2 == 0)
                    {
                        result[1, j] = 555;
                    }
                }
            }

            return result;
        }

        public void SaveResultToFile(string path, int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            string[] lines = new string[rows];

            for (int i = 0; i < rows; i++)
            {
                string[] rowElements = new string[cols];
                for (int j = 0; j < cols; j++)
                {
                    rowElements[j] = matrix[i, j].ToString();
                }
                lines[i] = string.Join(";", rowElements);
            }

            File.WriteAllLines(path, lines);
        }
    }
}