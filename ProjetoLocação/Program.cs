
using System;
using System.Globalization;

class Program
{
    static Empresa empresa = new Empresa();

    static void Main(string[] args)
    {
        int opcao = -1;

        while (opcao != 0)
        {
            Console.WriteLine("\n======= LOCACAO DE EQUIPAMENTOS =======");
            Console.WriteLine("0 - Sair");
            Console.WriteLine("1 - Cadastrar tipo de equipamento");
            Console.WriteLine("2 - Consultar tipo de equipamento");
            Console.WriteLine("3 - Cadastrar equipamento");
            Console.WriteLine("4 - Registrar contrato de locacao");
            Console.WriteLine("5 - Consultar contratos de locacao");
            Console.WriteLine("6 - Liberar contrato de locacao");
            Console.WriteLine("7 - Consultar contratos liberados");
            Console.WriteLine("8 - Devolver equipamentos");
            Console.WriteLine("=======================================");

            opcao = LerInteiro("Escolha uma opcao: ");

            switch (opcao)
            {
                case 0:
                    Console.WriteLine("Sistema encerrado.");
                    break;

                case 1:
                    CadastrarTipo();
                    break;

                case 2:
                    ConsultarTipo();
                    break;

                case 3:
                    CadastrarEquipamento();
                    break;

                case 4:
                    RegistrarContrato();
                    break;

                case 5:
                    ConsultarContratos();
                    break;

                case 6:
                    LiberarContrato();
                    break;

                case 7:
                    ConsultarLiberados();
                    break;

                case 8:
                    DevolverEquipamentos();
                    break;

                default:
                    Console.WriteLine("Opcao invalida!");
                    break;
            }
        }
    }

    // 1 - CADASTRAR TIPO

    static void CadastrarTipo()
    {
        Console.Write("Nome do tipo de equipamento: ");
        string nome = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nome))
        {
            Console.WriteLine("Nome invalido!");
            return;
        }

        decimal valor = LerDecimal("Valor da diaria: R$ ");

        if (valor <= 0)
        {
            Console.WriteLine("O valor deve ser maior que zero!");
            return;
        }

        TipoEquipamento tipo =
            empresa.CadastrarTipo(nome, valor);

        Console.WriteLine("Tipo cadastrado com sucesso!");
        Console.WriteLine("ID: " + tipo.Id);
    }

    // 2 - CONSULTAR TIPO

    static void ConsultarTipo()
    {
        int id = LerInteiro("Informe o ID do tipo: ");

        TipoEquipamento tipo = empresa.PesquisarTipo(id);

        if (tipo == null)
        {
            Console.WriteLine("Tipo nao encontrado!");
            return;
        }

        Console.WriteLine("\nID: " + tipo.Id);
        Console.WriteLine("Nome: " + tipo.Nome);
        Console.WriteLine(
            "Valor da diaria: R$ " +
            tipo.ValorDiaria.ToString("N2")
        );

        Console.WriteLine("\nEquipamentos cadastrados:");

        if (tipo.Itens.Count == 0)
        {
            Console.WriteLine("Nenhum equipamento cadastrado.");
        }
        else
        {
            foreach (Equipamento equipamento in tipo.Itens)
            {
                string situacao = equipamento.Avariado
                    ? "AVARIADO"
                    : "Em condicao de uso";

                Console.WriteLine(
                    "Patrimonio: " + equipamento.Patrimonio +
                    " | " + situacao
                );
            }
        }

        Console.WriteLine(
            "\nEquipamentos disponiveis para locacao: " +
            tipo.Disponiveis.Count
        );
    }

    // 3 - CADASTRAR EQUIPAMENTO

    static void CadastrarEquipamento()
    {
        int idTipo = LerInteiro("Informe o ID do tipo: ");

        TipoEquipamento tipo = empresa.PesquisarTipo(idTipo);

        if (tipo == null)
        {
            Console.WriteLine("Tipo nao encontrado!");
            return;
        }

        int patrimonio =
            LerInteiro("Numero do patrimonio: ");

        bool avariado =
            LerSimNao("O equipamento esta avariado? (S/N): ");

        bool resultado = empresa.CadastrarEquipamento(
            idTipo,
            patrimonio,
            avariado
        );

        if (resultado)
            Console.WriteLine("Equipamento cadastrado com sucesso!");
        else
            Console.WriteLine("Patrimonio ja cadastrado ou tipo invalido!");
    }

    // 4 - REGISTRAR CONTRATO

    static void RegistrarContrato()
    {
        Console.Write("Nome do cliente: ");
        string nomeCliente = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nomeCliente))
        {
            Console.WriteLine("Nome do cliente invalido!");
            return;
        }

        DateTime dataSaida =
            LerData("Data de saida (dd/MM/yyyy): ");

        DateTime dataRetorno =
            LerData("Data de retorno (dd/MM/yyyy): ");

        if (dataRetorno.Date < dataSaida.Date)
        {
            Console.WriteLine("A data de retorno nao pode ser anterior a saida!");
            return;
        }

        Contrato contrato = empresa.RegistrarContrato(
            nomeCliente,
            dataSaida,
            dataRetorno
        );

        if (contrato == null)
        {
            Console.WriteLine("Nao foi possivel registrar o contrato.");
            return;
        }

        Console.WriteLine(
            "\nContrato registrado! Numero: " + contrato.Numero
        );

        Console.WriteLine("\nTipos de equipamentos disponiveis:");

        foreach (TipoEquipamento tipo in empresa.ListarTipos())
        {
            Console.WriteLine(
                tipo.Id + " - " + tipo.Nome +
                " | Diaria: R$ " + tipo.ValorDiaria.ToString("N2") +
                " | Disponiveis: " + tipo.Disponiveis.Count
            );
        }

        Console.WriteLine(
            "\nInforme os tipos e quantidades que o cliente deseja."
        );

        Console.WriteLine("Digite 0 no ID para finalizar.");

        bool adicionouItem = false;

        while (true)
        {
            int idTipo = LerInteiro("\nID do tipo de equipamento: ");

            if (idTipo == 0)
                break;

            TipoEquipamento tipo = empresa.PesquisarTipo(idTipo);

            if (tipo == null)
            {
                Console.WriteLine("Tipo nao encontrado!");
                continue;
            }

            int quantidade = LerInteiro("Quantidade desejada: ");

            if (quantidade <= 0)
            {
                Console.WriteLine("Quantidade invalida!");
                continue;
            }

            bool resultado = empresa.AdicionarItemContrato(
                contrato.Numero,
                idTipo,
                quantidade
            );

            if (resultado)
            {
                Console.WriteLine("Item adicionado ao contrato!");
                adicionouItem = true;
            }
            else
            {
                Console.WriteLine("Nao foi possivel adicionar o item.");
            }
        }

        if (!adicionouItem)
        {
            empresa.CancelarContrato(contrato.Numero);
            Console.WriteLine("Contrato cancelado: nenhum item foi informado.");
            return;
        }

        Console.WriteLine(
            "\nContrato " + contrato.Numero +
            " registrado com sucesso!"
        );
    }

    // 5 - CONSULTAR CONTRATOS

    static void ConsultarContratos()
    {
        var contratos = empresa.ListarContratos();

        if (contratos.Count == 0)
        {
            Console.WriteLine("Nenhum contrato cadastrado.");
            return;
        }

        foreach (Contrato contrato in contratos)
        {
            Console.WriteLine("\n================================");
            Console.WriteLine("Contrato: " + contrato.Numero);
            Console.WriteLine("Cliente: " + contrato.NomeCliente);
            Console.WriteLine(
                "Saida: " + contrato.DataSaida.ToString("dd/MM/yyyy")
            );
            Console.WriteLine(
                "Retorno: " + contrato.DataRetorno.ToString("dd/MM/yyyy")
            );

            Console.WriteLine(
                "Situacao: " +
                (contrato.Liberado ? "Liberado" : "Aguardando liberacao")
            );

            Console.WriteLine("Itens contratados:");

            foreach (ItemContratado item in contrato.ItensContratados)
            {
                Console.WriteLine(
                    item.Tipo.Nome +
                    " | Quantidade: " + item.Quantidade
                );
            }
        }
    }

    // 6 - LIBERAR CONTRATO

    static void LiberarContrato()
    {
        int numero = LerInteiro("Numero do contrato: ");

        Contrato contrato = empresa.PesquisarContrato(numero);

        if (contrato == null)
        {
            Console.WriteLine("Contrato nao encontrado!");
            return;
        }

        bool resultado = empresa.LiberarContrato(numero);

        if (!resultado)
        {
            Console.WriteLine(
                "Nao foi possivel liberar. Verifique a disponibilidade dos equipamentos."
            );
            return;
        }

        Console.WriteLine("\nContrato liberado com sucesso!");
        Console.WriteLine("Equipamentos retirados do estoque:");

        foreach (Equipamento equipamento in contrato.ItensLiberados)
        {
            Console.WriteLine(
                "Patrimonio: " + equipamento.Patrimonio
            );
        }
    }

    // 7 - CONSULTAR CONTRATOS LIBERADOS

    static void ConsultarLiberados()
    {
        var contratos = empresa.ListarContratosLiberados();

        if (contratos.Count == 0)
        {
            Console.WriteLine("Nenhum contrato liberado.");
            return;
        }

        foreach (Contrato contrato in contratos)
        {
            Console.WriteLine("\n================================");
            Console.WriteLine("Contrato: " + contrato.Numero);
            Console.WriteLine("Cliente: " + contrato.NomeCliente);

            Console.WriteLine(
                "Equipamentos ainda nao devolvidos: " +
                contrato.ItensLiberados.Count
            );

            Console.WriteLine("\nPilha de equipamentos:");

            foreach (Equipamento equipamento in contrato.ItensLiberados)
            {
                Console.WriteLine(
                    "Patrimonio: " + equipamento.Patrimonio
                );
            }
        }
    }

    // 8 - DEVOLVER EQUIPAMENTOS

    static void DevolverEquipamentos()
    {
        int numero = LerInteiro("Numero do contrato: ");

        Contrato contrato = empresa.PesquisarContrato(numero);

        if (contrato == null || !contrato.Liberado)
        {
            Console.WriteLine("Contrato liberado nao encontrado!");
            return;
        }

        if (contrato.ItensLiberados.Count == 0)
        {
            Console.WriteLine("Todos os equipamentos ja foram devolvidos.");
            return;
        }

        Console.WriteLine("\nDevolucao dos equipamentos em ordem de pilha.");

        while (contrato.ItensLiberados.Count > 0)
        {
            Equipamento equipamento =
                empresa.ProximoEquipamentoParaDevolucao(numero);

            Console.WriteLine(
                "\nProximo patrimonio a devolver: " +
                equipamento.Patrimonio
            );

            bool avariado = LerSimNao(
                "O equipamento retornou avariado? (S/N): "
            );

            empresa.DevolverEquipamento(numero, avariado);

            if (avariado)
                Console.WriteLine("Equipamento marcado como avariado.");
            else
                Console.WriteLine("Equipamento devolvido ao estoque.");
        }

        Console.WriteLine("\nTodos os equipamentos foram devolvidos!");

        empresa.FinalizarDevolucao(numero);
    }

    // METODOS AUXILIARES

    static int LerInteiro(string mensagem)
    {
        int valor;

        while (true)
        {
            Console.Write(mensagem);

            if (int.TryParse(Console.ReadLine(), out valor))
                return valor;

            Console.WriteLine("Digite um numero valido!");
        }
    }

    static decimal LerDecimal(string mensagem)
    {
        decimal valor;

        while (true)
        {
            Console.Write(mensagem);

            string entrada = Console.ReadLine();

            if (decimal.TryParse(
                entrada,
                NumberStyles.Number,
                CultureInfo.GetCultureInfo("pt-BR"),
                out valor))
            {
                return valor;
            }

            Console.WriteLine("Digite um valor valido!");
        }
    }

    static DateTime LerData(string mensagem)
    {
        DateTime data;

        while (true)
        {
            Console.Write(mensagem);

            if (DateTime.TryParseExact(
                Console.ReadLine(),
                "dd/MM/yyyy",
                CultureInfo.GetCultureInfo("pt-BR"),
                DateTimeStyles.None,
                out data))
            {
                return data;
            }

            Console.WriteLine("Data invalida! Use dd/MM/yyyy.");
        }
    }

    static bool LerSimNao(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);

            string resposta = Console.ReadLine().Trim().ToUpper();

            if (resposta == "S")
                return true;

            if (resposta == "N")
                return false;

            Console.WriteLine("Digite S para sim ou N para nao.");
        }
    }
}
