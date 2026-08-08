using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backend
{
    public enum PersonaEstado : byte
    {
        Susceptible = 0,
        Infectado = 1,
        Recuperado = 2,
        Muerto = 3
    }
}

