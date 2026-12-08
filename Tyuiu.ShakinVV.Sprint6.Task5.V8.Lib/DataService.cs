using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.ShakinVV.Sprint6.Task5.V8.Lib
{
    public class DataService : ISprint6Task5V8
    {
        public double[] LoadFromDataFile(string path)
        {
            List<double> result = new List<double>();

            if (!File.Exists(path))
                return result.ToArray();

            string[] lines = File.ReadAllLines(path);

            foreach (string line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    string normalized = line.Replace(',', '.');
                    if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
                    {
                        if (val < 0)
                        {
                            result.Add(Math.Round(val, 3));
                        }
                    }
                }
            }

            return result.ToArray();
        }
    }
}