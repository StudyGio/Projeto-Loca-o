using System;
using System.Collections.Generic;
using System.Text;

public class Contrato
{
    public int Numero { get; set; }
    public string NomeCliente { get; set; }
    public DateTime DataSaida { get; set; }
    public DateTime DataRetorno { get; set; }

    public List<ItemContratado> ItensContratados { get; set; }

    public Stack<Equipamento> ItensLiberados { get; set; }

    public bool Liberado { get; set; }

    public Contrato(
        int numero,
        string nomeCliente,
        DateTime dataSaida,
        DateTime dataRetorno)
    {
        Numero = numero;
        NomeCliente = nomeCliente;
        DataSaida = dataSaida;
        DataRetorno = dataRetorno;

        ItensContratados = new List<ItemContratado>();
        ItensLiberados = new Stack<Equipamento>();

        Liberado = false;
    }

    public void AdicionarItem(TipoEquipamento tipo, int quantidade)
    {
        ItemContratado existente =
            ItensContratados.Find(i => i.Tipo.Id == tipo.Id);

        if (existente != null)
        {
            existente.Quantidade += quantidade;
        }
        else
        {
            ItensContratados.Add(
                new ItemContratado(tipo, quantidade)
            );
        }
    }

    public decimal CalcularValor()
    {
        int dias = (DataRetorno.Date - DataSaida.Date).Days;

        if (dias < 1)
            dias = 1;

        decimal total = 0;

        foreach (ItemContratado item in ItensContratados)
        {
            total += item.Quantidade *
                     item.Tipo.ValorDiaria *
                     dias;
        }

        return total;
    }
}
