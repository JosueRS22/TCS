using System;
using System.Collection.Generic;
using System.Ling;
using System.text;
using System.Threading.Tasks;

namespace PatronAdapter_CSharp
{
    public abstract class Motor
    {
        public abstract void Acelerar();

        public abstract void Arrancar();

        public abstract void Detener();

        public abstract void CargarCombustible();
    }
}