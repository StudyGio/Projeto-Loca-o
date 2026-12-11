using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Locação___Pilhas
{
    internal class ItemContrato
    {
        public TipoEquipamento Tipo { get; }
        public int Quantidade { get; set; }

        public ItemContrato(TipoEquipamento tipo, int quantidade)
        {
            Tipo = tipo;
            Quantidade = quantidade;
        }

        public decimal CalcularSubtotal(int dias)
        {
            return Tipo.ValorDiaria * Quantidade * dias;
        }
    }
}
