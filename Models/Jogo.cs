using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CopaApi.Models;
using CopaHAS.Models.Enuns;



namespace CopaHAS.Models
{
    public class Jogo
    {
        public int Id { get; set; }
        public DateTime DataHora {get; set;}
        public int EstadioId {get; set;} //foreign key

        public Estadio EstadioIdNavegacao { get; set; }

        //N:N
        public List<JogoSelecao> JogosSelecao { get; set; } = new List<JogoSelecao>();
    }
}