using System;
using System.Collection.Generic;
using System.Ling;
using System.text;
using System.Threading.Tasks;

namespace PatronAdapter_CSharp
{
    public class MotorElectricoAdapter : Motor
    {
        MotorElectricoAdapter motorElectrico = new MotorElectrico();

        public override void Acelerar()
        {
            motorElectrico.Mover();
        }

        public override void Arrancar()
        {
            motorElectrico.Conectar();
            motorElectrico.Activar();
        }

        public override void CargarCombustible()
        {
            motorElectrico.Enchufar();
        }

        public override void Detener()
        {
            motorElectrico.Desactivar();
            motorElectrico.Parar();
        }
    }
}