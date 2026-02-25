using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimbreVirtual.Models
{
    internal class NotificacionItem
    {
        public string Texto { get; set; }
        public int ImageIndex { get; set; }
        public string Consultorio { get; set; }

        // Esto es importante para que el ListBox muestre el texto
        public override string ToString()
        {
            return Texto;
        }
    }
}
