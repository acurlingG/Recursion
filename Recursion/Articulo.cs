using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recursion
{
    internal class Articulo
    {

        // Atributos de la clase
        public int codigo { get; set; }
        public string descripcion { get; set; }
        public float precio { get; set; }

        // constructor de la clases
        public Articulo(int codigo, string descripcion, float precio)
        {
            this.codigo = codigo;
            this.descripcion = descripcion;
            this.precio = precio;
        }

        public Articulo()
        {
        }

        public void AgregarArticulo() { }
        public void BorrarArticulo() { }
        public void ModificarArticulos() { }

        public void CosultarArticulos() { }



    }
}
