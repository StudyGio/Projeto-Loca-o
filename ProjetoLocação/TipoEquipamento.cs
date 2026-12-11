using System;
using System.Collections.Generic;
using System.Text;


public class TipoEquipamento
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public decimal ValorDiaria { get; set; }

    public List<Equipamento> Itens { get; set; }
    public Queue<Equipamento> Disponiveis { get; set; }

    public TipoEquipamento(int id, string nome, decimal valorDiaria)
    {
        Id = id;
        Nome = nome;
        ValorDiaria = valorDiaria;

        Itens = new List<Equipamento>();
        Disponiveis = new Queue<Equipamento>();
    }

    public bool AdicionarEquipamento(Equipamento equipamento)
    {
        if (Itens.Exists(e => e.Patrimonio == equipamento.Patrimonio))
            return false;

        Itens.Add(equipamento);

        if (!equipamento.Avariado)
        {
            Disponiveis.Enqueue(equipamento);
        }

        return true;
    }

    public Equipamento RetirarDisponivel()
    {
        if (Disponiveis.Count == 0)
            return null;

        return Disponiveis.Dequeue();
    }

    public void DevolverEquipamento(Equipamento equipamento)
    {
        if (!equipamento.Avariado)
        {
            Disponiveis.Enqueue(equipamento);
        }
    }
}
