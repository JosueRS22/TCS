using System;
using System.Collection.Generic;
using System.Ling;
using System.text;
using System.Threading.Tasks;

namespace AdapterDemo.Framework
{
    public interface IGraphic
    {
        void Generate(Spreadsheet doc);
    }
}