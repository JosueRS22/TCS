using System;
using System.Collection.Generic;
using System.Ling;
using System.text;
using System.Threading.Tasks;

namespace PatronAdapter_CSharp
{
    public class MotorElectrico
    {
        bool _conectado;
        bool _activo;

        bool _moviendo;

        public void Conectar()
        {
            if (_conectado)
                Console.WriteLine("Imposible conectar un motor electico ya conectado");
            else
            {
                _conectado = true;
                Console.WriteLine("Motor Conectado");
            }
        }

        public void Activar()
        {
            if (!_conectado)
                Console.WriteLine("Imposible activar un motor no conectado");
            else
            {
                _activo = true;
                Console.WriteLine("Motor activado");
            }
        }

        public void Mover()
        {
            if (_conectado && _activo)
                Console.WriteLine("Moviendo vehiculo con motor electico");
            else
            {
                Console.WriteLine("Motor debe estar conectado y activo");
            }
        }

        public void Parar()
        {
            if (_moviendo)
            {
                _moviendo = false;
                Console.WriteLine("Parando vehiculo con motor electico");
            }
            else
            {
                Console.WriteLine("Vehiculo inmovil");
            }
        }

        public void Desconectar()
        {
            if (_conectado)
                Console.WriteLine("Motor desconectado");
            else
            {
                Console.WriteLine("Desconectando motor...");
            }
        }

        public void Desactivar()
        {
            if (_activo)
            {
                _activo = false;
            }
            else
            {
                Console.WriteLine("Vehiculo inmovil");
            }
        }
        
        public void Enchufar()
        {
            if (!_activo)
            {
                _activo = false;
                Console.WriteLine("Motor cargando");
            }
            else
            {
                Console.WriteLine("Imposible enchufar motor activo");
            }
        }

    }
}