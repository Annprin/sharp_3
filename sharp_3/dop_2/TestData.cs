using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace dop_2
{
    public class TestData : IDataErrorInfo
    {
        public double a { get; set; }
        public int n { get; set; }
        public double b { get; set; }
        public double[] grid { get; set; }
        public double[] func { get; set; }
        public Plotter? plotModel { get; set; }
        public TestData()
        {
            a = 0;
            b = 10;
            n = 10;
            grid = new double[n];
            func = new double[n];
            InitializeThroughControl();
        }
        public string Error { get { return "Incorrect data."; } }
        public string this[string propertyName]
        {
            get
            {
                string? error = null;
                switch (propertyName)
                {
                    case "a>=b":
                        if (a >= b)
                            error = "Некорректно введены концы отрезка";
                        break;
                    default:
                        break;
                }
                return error;
            }
        }
        public void InitializeThroughControl()
        {
            for (int i = 0; i < n; i++)
            {
                double value = a + (b - a) * ((double)i / (n - 1));
                grid[i] = value;
            }
            for (int i = 0; i < n; i++)
            {
                func[i] = Math.Sin(grid[i]);
            }
            //MessageBox.Show($"{grid[1]} {func[1]}");
            plotModel = new Plotter(grid, func);
        }
    }
}
