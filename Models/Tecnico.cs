using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CopaHAS.Models.Enuns;



namespace CopaHAS.Models
{
    public class Tecnico
    {
        public int Id { get; set; }
        public string Nome {get; set;} = string.Empty;
        public int SelecaoID {get; set;} //foreign key
        public Selecao SelecaoIdNavegacao { get; set; } //Navegacao (1:1)

    }
}