using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

public class Empresa
{
    private List<TipoEquipamento> tipos;
    private List<Contrato> contratos;

    private int proximoIdTipo = 1;
    private int proximoNumeroContrato = 1;

    public Empresa()
    {
        tipos = new List<TipoEquipamento>();
        contratos = new List<Contrato>();
    }

    // TIPOS DE EQUIPAMENTO

    public TipoEquipamento CadastrarTipo(
        string nome,
        decimal valorDiaria)
    {
        TipoEquipamento tipo = new TipoEquipamento(
            proximoIdTipo,
            nome,
            valorDiaria
        );

        tipos.Add(tipo);
        proximoIdTipo++;

        return tipo;
    }

    public TipoEquipamento PesquisarTipo(int id)
    {
        return tipos.Find(t => t.Id == id);
    }

    public List<TipoEquipamento> ListarTipos()
    {
        return tipos;
    }

    // EQUIPAMENTOS

    public bool CadastrarEquipamento(
        int idTipo,
        int patrimonio,
        bool avariado)
    {
        TipoEquipamento tipo = PesquisarTipo(idTipo);

        if (tipo == null)
            return false;

        foreach (TipoEquipamento t in tipos)
        {
            if (t.Itens.Exists(e => e.Patrimonio == patrimonio))
                return false;
        }

        Equipamento equipamento =
            new Equipamento(patrimonio, avariado);

        return tipo.AdicionarEquipamento(equipamento);
    }

    // CONTRATOS

    public Contrato RegistrarContrato(
        string nomeCliente,
        DateTime dataSaida,
        DateTime dataRetorno)
    {
        if (dataRetorno.Date < dataSaida.Date)
            return null;

        Contrato contrato = new Contrato(
            proximoNumeroContrato,
            nomeCliente,
            dataSaida,
            dataRetorno
        );

        contratos.Add(contrato);
        proximoNumeroContrato++;

        return contrato;
    }

    public Contrato PesquisarContrato(int numero)
    {
        return contratos.Find(c => c.Numero == numero);
    }

    public List<Contrato> ListarContratos()
    {
        return contratos;
    }

    public List<Contrato> ListarContratosLiberados()
    {
        return contratos.FindAll(c => c.Liberado);
    }

    // ADICIONAR ITENS AO CONTRATO

    public bool AdicionarItemContrato(
        int numeroContrato,
        int idTipo,
        int quantidade)
    {
        Contrato contrato = PesquisarContrato(numeroContrato);
        TipoEquipamento tipo = PesquisarTipo(idTipo);

        if (contrato == null || tipo == null)
            return false;

        if (contrato.Liberado || quantidade <= 0)
            return false;

        contrato.AdicionarItem(tipo, quantidade);

        return true;
    }

    // LIBERAR CONTRATO

    public bool LiberarContrato(int numeroContrato)
    {
        Contrato contrato = PesquisarContrato(numeroContrato);

        if (contrato == null || contrato.Liberado)
            return false;

        if (contrato.ItensContratados.Count == 0)
            return false;

        // Primeiro verifica se existe quantidade suficiente.
        foreach (ItemContratado item in contrato.ItensContratados)
        {
            if (item.Tipo.Disponiveis.Count < item.Quantidade)
                return false;
        }

        // Se todos possuem quantidade suficiente, faz a retirada.
        foreach (ItemContratado item in contrato.ItensContratados)
        {
            for (int i = 0; i < item.Quantidade; i++)
            {
                Equipamento equipamento =
                    item.Tipo.RetirarDisponivel();

                contrato.ItensLiberados.Push(equipamento);
            }
        }

        contrato.Liberado = true;

        return true;
    }

    // DEVOLVER EQUIPAMENTOS

    public Equipamento ProximoEquipamentoParaDevolucao(
        int numeroContrato)
    {
        Contrato contrato = PesquisarContrato(numeroContrato);

        if (contrato == null || !contrato.Liberado)
            return null;

        if (contrato.ItensLiberados.Count == 0)
            return null;

        return contrato.ItensLiberados.Peek();
    }

    public bool DevolverEquipamento(
        int numeroContrato,
        bool avariado)
    {
        Contrato contrato = PesquisarContrato(numeroContrato);

        if (contrato == null || !contrato.Liberado)
            return false;

        if (contrato.ItensLiberados.Count == 0)
            return false;

        // Retira o equipamento que está no topo da pilha.
        Equipamento equipamento =
            contrato.ItensLiberados.Pop();

        equipamento.Avariado = avariado;

        // Encontra o tipo ao qual o equipamento pertence.
        TipoEquipamento tipo = tipos.Find(
            t => t.Itens.Contains(equipamento)
        );

        if (tipo != null)
        {
            tipo.DevolverEquipamento(equipamento);
        }

        // Quando todos os equipamentos retornarem,
        // o contrato será removido.
        if (contrato.ItensLiberados.Count == 0)
        {
            return true;
        }

        return true;
    }

    public bool FinalizarDevolucao(int numeroContrato)
    {
        Contrato contrato = PesquisarContrato(numeroContrato);

        if (contrato == null)
            return false;

        if (!contrato.Liberado ||
            contrato.ItensLiberados.Count > 0)
            return false;

        decimal valor = contrato.CalcularValor();

        Console.WriteLine(
            "Valor total da locacao: R$ " +
            valor.ToString("N2")
        );

        contratos.Remove(contrato);

        return true;
    }


    public bool CancelarContrato(int numero)
    {
        Contrato contrato = PesquisarContrato(numero);

        if (contrato == null || contrato.Liberado)
            return false;

        return contratos.Remove(contrato);
    }

}
