using System;
using System.Collection.Generic;
using System.Ling;
using System.text;
using System.Threading.Tasks;

namespace AdapterDemo.Framework
{
    public class EarthAdapter : IGraphic
    {
        private EarthAdapter earth;

        public EarthAdapter(EarthAdapter earth)
        {
            this.earth = earth;
        }
        
        public void Generate(Spreadsheet doc)
        {
            earth.Render(doc);
        }
    }
}