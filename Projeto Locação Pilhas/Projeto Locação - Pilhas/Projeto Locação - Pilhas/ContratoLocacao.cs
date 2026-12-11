using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Locação___Pilhas
{
    internal class ContratoLocacao
    {
        public int Id { get; }
        public DateTime DataSaida { get; set; }
        public DateTime DataRetorno { get; set; }
        public bool Liberado { get; set; }

        public List<ItemContrato> ItensContratados { get; } = new List<ItemContrato>();

        // Pilha (LIFO) para controle dos itens físicos retirados e conferência na devolução
        public Stack<Equipamento> ItensLiberados { get; } = new Stack<Equipamento>();

        public ContratoLocacao(int id, DateTime dataSaida, DateTime dataRetorno)
        {
            Id = id;
            DataSaida = dataSaida;
            DataRetorno = dataRetorno;
            Liberado = false;
        }

        public void AdicionarItem(TipoEquipamento tipo, int quantidade)
        {
            var existente = ItensContratados.FirstOrDefault(i => i.Tipo.Id == tipo.Id);
            if (existente != null)
                existente.Quantidade += quantidade;
            else
                ItensContratados.Add(new ItemContrato(tipo, quantidade));
        }

        public int CalcularDias()
        {
            int dias = (DataRetorno.Date - DataSaida.Date).Days;
            return dias <= 0 ? 1 : dias; // Mínimo de 1 diária
        }

        public decimal CalcularValorTotal()
        {
            int dias = CalcularDias();
            return ItensContratados.Sum(item => item.CalcularSubtotal(dias));
        }
    }
}
