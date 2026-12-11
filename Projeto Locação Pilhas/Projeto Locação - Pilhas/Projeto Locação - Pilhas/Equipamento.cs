using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Locação___Pilhas
{
    internal class Equipamento
    {
        public int IdPatrimonio { get; }
        public bool Avariado { get; set; }
        public bool Locado { get; set; }
        public TipoEquipamento Tipo { get; }

        public Equipamento(int idPatrimonio, TipoEquipamento tipo, bool avariado = false)
        {
            IdPatrimonio = idPatrimonio;
            Tipo = tipo;
            Avariado = avariado;
            Locado = false;
        }

        public override string ToString()
        {
            string statusAvaria = Avariado ? "AVARIADO" : "OK";
            string statusLocacao = Locado ? "Locado" : "Em estoque";
            return $"Patrimônio #{IdPatrimonio} | Tipo: {Tipo.Descricao} | Estado: {statusAvaria} | Situação: {statusLocacao}";
        }
    }
}
