using System;
using System.Collection.Generic;
using System.Ling;
using System.text;
using System.Threading.Tasks;

namespace AdapterDemo.Framework
{
    public class BarChartRace : IGraphic
    {
        public void Generate(Spreadsheet doc)
        {
            Console.WriteLine("Showing Bar Chart graphic");
        }
    }
}