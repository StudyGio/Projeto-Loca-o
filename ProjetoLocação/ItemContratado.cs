using System;
using System.Collections.Generic;
using System.Text;


public class ItemContratado
{
    public TipoEquipamento Tipo { get; set; }
    public int Quantidade { get; set; }

    public ItemContratado(TipoEquipamento tipo, int quantidade)
    {
        Tipo = tipo;
        Quantidade = quantidade;
    }
}
