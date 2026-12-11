using System;
using System.Collections.Generic;
using System.Text;


public class Equipamento
{
    public int Patrimonio { get; set; }
    public bool Avariado { get; set; }

    public Equipamento(int patrimonio, bool avariado)
    {
        Patrimonio = patrimonio;
        Avariado = avariado;
    }
}
