using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Locação___Pilhas
{
    internal class TipoEquipamento
    {
        public int Id { get; }
        public string Descricao { get; set; }
        public decimal ValorDiaria { get; set; }

        // Fila (FIFO) para garantir a rotatividade dos itens disponíveis
        public Queue<Equipamento> Estoque { get; } = new Queue<Equipamento>();

        // Registro completo para consulta de todos os itens cadastrados (inclusive os locados)
        public List<Equipamento> TodosItens { get; } = new List<Equipamento>();

        public TipoEquipamento(int id, string descricao, decimal valorDiaria)
        {
            Id = id;
            Descricao = descricao;
            ValorDiaria = valorDiaria;
        }

        public void AdicionarEquipamento(Equipamento equipamento)
        {
            TodosItens.Add(equipamento);
            Estoque.Enqueue(equipamento);
        }

        public int ContarDisponiveis()
        {
            return Estoque.Count(e => !e.Avariado);
        }

        public Equipamento RetirarParaLocacao()
        {
            int totalNaFila = Estoque.Count;
            int verificados = 0;

            while (verificados < totalNaFila)
            {
                Equipamento item = Estoque.Dequeue();

                if (!item.Avariado)
                {
                    item.Locado = true;
                    return item;
                }

                // Itens avariados não podem ser locados; voltam para o fim da fila
                Estoque.Enqueue(item);
                verificados++;
            }

            return null;
        }

        public void DevolverAoEstoque(Equipamento equipamento)
        {
            equipamento.Locado = false;
            // Entra no final da fila para garantir alternância no uso
            Estoque.Enqueue(equipamento);
        }
    }
}
