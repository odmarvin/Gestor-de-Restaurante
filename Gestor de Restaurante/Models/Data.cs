using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gestor_de_Restaurante.Models;

namespace Gestor_de_Restaurante.Models
{
    public static class Datos
    {
        public static List<Categoria> categorias = new List<Categoria>
        {
            new Categoria { id = 1, nombre = "Entradas" },
            new Categoria { id = 2, nombre = "Principales" },
            new Categoria { id = 3, nombre = "Postres" },
            new Categoria { id = 4, nombre = "Bebidas" },
        };

        public static List<Platillo> platillos = new List<Platillo>();
    }
}
