using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroContatos.Models
{
    public class Contact
    {
        public int CodContato { get; set; }
        public string Nome { get; set; }
        public string Sexo { get; set; }
        public DateTime Data { get; set; }
        public string Cidade { get; set; }
    }
}
