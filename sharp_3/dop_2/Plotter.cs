using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Legends;

namespace dop_2
{
    public class Plotter
    {   
        private readonly double[] func;
        private readonly double[] grid;
        public PlotModel plotModel { get; set; }
        public Plotter(double[] grid, double[] func)
        {
            this.func = func;
            this.grid = grid;
            plotModel = new PlotModel { Title = "График sin(x)" };
            AddSeries();
        }

        private void AddSeries()
        {
            List<DataPoint> list = new List<DataPoint>();
            var points = grid;
            var values = func;
            for (int i = 0; i < points.Length; i++)
            {
                list.Add(new DataPoint(points[i], values[i]));
            }
            AddSeries(list, OxyColors.Red, "Дискретные значения функции");
        }

        private void AddSeries(IEnumerable<DataPoint> points, OxyColor color, string title)
        {
            var lineSeries = new LineSeries
            {
                Title = title,
                MarkerType = MarkerType.Diamond,
                Color = OxyColors.Transparent,
                MarkerSize = 5,
                MarkerFill = color,
                MarkerStroke = color,
                MarkerStrokeThickness = 2.3
            };

            foreach (var point in points)
                lineSeries.Points.Add(point);

            var legend = new Legend { LegendPosition = LegendPosition.LeftTop, LegendPlacement = LegendPlacement.Inside };
            plotModel.Legends.Add(legend);
            plotModel.Series.Add(lineSeries);
        }
    }
}
