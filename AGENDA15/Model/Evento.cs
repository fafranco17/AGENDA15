using System;

namespace AGENDA15.Models
{
    public class Evento
    {
        public string Nome { get; set; }
        public DateTime DataInicio { get; set; } = DateTime.Today;
        public DateTime DataTermino { get; set; } = DateTime.Today.AddDays(1);
        public int NumeroParticipantes { get; set; }
        public string Local { get; set; }
        public decimal CustoPorParticipante { get; set; }
        public TimeSpan Duracao => DataTermino - DataInicio;
        public int DuracaoDias => Duracao.Days;
        public decimal CustoTotal => NumeroParticipantes * CustoPorParticipante;
    }
}