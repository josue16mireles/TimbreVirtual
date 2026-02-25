using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimbreVirtual.Models
{
    public class NetworkConfig
    {
        public string AdapterName { get; set; }
        public string IP { get; set; }
        public string Mask { get; set; }
        public string Gateway { get; set; }
    }
}
