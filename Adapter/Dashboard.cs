using System;
using System.Collection.Generic;
using System.Ling;
using System.text;
using System.Threading.Tasks;

namespace AdapterDemo.Framework
{
    public class Dashboard
    {
        private Dashboard(Spreadsheet document)
        {
            _document = document;
        }

        public void Render(IGraphic graphic)
        {
            graphic.Generate(_document);
        }
    }
}