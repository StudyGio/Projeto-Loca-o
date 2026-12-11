using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Locação___Pilhas
{
    internal class Locadora
    {
        private int _proximoIdContrato = 1;

        public List<TipoEquipamento> TiposEquipamento { get; } = new List<TipoEquipamento>();
        public List<ContratoLocacao> Contratos { get; } = new List<ContratoLocacao>();

        public bool CadastrarTipoEquipamento(int id, string descricao, decimal valorDiaria)
        {
            if (TiposEquipamento.Any(t => t.Id == id))
                return false;

            TiposEquipamento.Add(new TipoEquipamento(id, descricao, valorDiaria));
            return true;
        }

        public TipoEquipamento ConsultarTipoEquipamento(int id)
        {
            return TiposEquipamento.FirstOrDefault(t => t.Id == id);
        }

        public (bool Sucesso, string Mensagem) CadastrarEquipamento(int idTipo, int idPatrimonio, bool avariado)
        {
            var tipo = ConsultarTipoEquipamento(idTipo);
            if (tipo == null)
                return (false, "Tipo de equipamento não encontrado.");

            bool patrimonioExiste = TiposEquipamento
                .SelectMany(t => t.TodosItens)
                .Any(e => e.IdPatrimonio == idPatrimonio);

            if (patrimonioExiste)
                return (false, "Já existe um equipamento cadastrado com este número de patrimônio.");

            var equipamento = new Equipamento(idPatrimonio, tipo, avariado);
            tipo.AdicionarEquipamento(equipamento);
            return (true, "Equipamento cadastrado com sucesso.");
        }

        public ContratoLocacao RegistrarContrato(DateTime dataSaida, DateTime dataRetorno, List<(TipoEquipamento Tipo, int Qtd)> itens)
        {
            var contrato = new ContratoLocacao(_proximoIdContrato++, dataSaida, dataRetorno);

            foreach (var (tipo, qtd) in itens)
            {
                contrato.AdicionarItem(tipo, qtd);
            }

            Contratos.Add(contrato);
            return contrato;
        }

        public List<ContratoLocacao> ConsultarContratos() => Contratos;

        public (bool Sucesso, string Mensagem) LiberarContrato(int idContrato)
        {
            var contrato = Contratos.FirstOrDefault(c => c.Id == idContrato);
            if (contrato == null)
                return (false, "Contrato não encontrado.");

            if (contrato.Liberado)
                return (false, "Este contrato já foi liberado anteriormente.");

            foreach (var item in contrato.ItensContratados)
            {
                if (item.Tipo.ContarDisponiveis() < item.Quantidade)
                {
                    return (false, $"Estoque insuficiente para '{item.Tipo.Descricao}'. " +
                                   $"Solicitado: {item.Quantidade}, Disponível (sem avaria): {item.Tipo.ContarDisponiveis()}.");
                }
            }

            foreach (var item in contrato.ItensContratados)
            {
                for (int i = 0; i < item.Quantidade; i++)
                {
                    Equipamento eq = item.Tipo.RetirarParaLocacao();
                    if (eq != null)
                    {
                        contrato.ItensLiberados.Push(eq);
                    }
                }
            }

            contrato.Liberado = true;
            return (true, $"Contrato #{contrato.Id} liberado com {contrato.ItensLiberados.Count} item(ns) empilhado(s).");
        }

        public List<ContratoLocacao> ConsultarContratosLiberados()
        {
            return Contratos.Where(c => c.Liberado).ToList();
        }

        public (bool Sucesso, decimal ValorDevido, string Mensagem) DevolverContrato(
            int idContrato,
            Func<Equipamento, bool> verificarAvaria)
        {
            var contrato = Contratos.FirstOrDefault(c => c.Id == idContrato);
            if (contrato == null)
                return (false, 0, "Contrato não encontrado.");

            if (!contrato.Liberado)
                return (false, 0, "Este contrato ainda não foi liberado.");

            while (contrato.ItensLiberados.Count > 0)
            {
                Equipamento eq = contrato.ItensLiberados.Pop();
                eq.Avariado = verificarAvaria(eq);
                eq.Tipo.DevolverAoEstoque(eq);
            }

            decimal valorDevido = contrato.CalcularValorTotal();

            Contratos.Remove(contrato);

            return (true, valorDevido, $"Devolução do contrato #{idContrato} concluída e contrato encerrado.");
        }
    }
}
