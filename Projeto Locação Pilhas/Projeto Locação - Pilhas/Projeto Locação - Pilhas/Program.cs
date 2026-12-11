using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace Projeto_Locação___Pilhas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var locadora = new Locadora();
            int opcao;

            do
            {
                Console.WriteLine("\n================ PROJETO LOCAÇÃO ================");
                Console.WriteLine("1. Cadastrar tipo de equipamento");
                Console.WriteLine("2. Consultar tipo de equipamento (com os respectivos itens)");
                Console.WriteLine("3. Cadastrar equipamento (item em um determinado tipo)");
                Console.WriteLine("4. Registrar Contrato de Locação");
                Console.WriteLine("5. Consultar Contratos de Locação (com itens contratados)");
                Console.WriteLine("6. Liberar Contrato de Locação");
                Console.WriteLine("7. Consultar Contratos de Locação liberados (com itens)");
                Console.WriteLine("8. Devolver equipamentos de Contrato de Locação liberado");
                Console.WriteLine("0. Sair");
                Console.Write("Escolha uma opção: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    Console.WriteLine("Opção inválida.");
                    continue;
                }

                Console.WriteLine();

                switch (opcao)
                {
                    case 1: CadastrarTipo(locadora); break;
                    case 2: ConsultarTipo(locadora); break;
                    case 3: CadastrarEquipamento(locadora); break;
                    case 4: RegistrarContrato(locadora); break;
                    case 5: ConsultarContratos(locadora); break;
                    case 6: LiberarContrato(locadora); break;
                    case 7: ConsultarContratosLiberados(locadora); break;
                    case 8: DevolverContrato(locadora); break;
                    case 0: Console.WriteLine("Encerrando sistema..."); break;
                    default: Console.WriteLine("Opção inexistente."); break;
                }

            } while (opcao != 0);
        }

        static void CadastrarTipo(Locadora locadora)
        {
            Console.Write("ID do tipo de equipamento: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("ID inválido."); return; }

            Console.Write("Descrição (ex: Computador, Datashow): ");
            string descricao = Console.ReadLine() ?? "";

            Console.Write("Valor da diária (R$): ");
            if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.CurrentCulture, out decimal valor) || valor <= 0)
            {
                Console.WriteLine("Valor inválido.");
                return;
            }

            bool ok = locadora.CadastrarTipoEquipamento(id, descricao, valor);
            Console.WriteLine(ok ? "Tipo cadastrado com sucesso!" : "Já existe um tipo com esse ID.");
        }

        static void ConsultarTipo(Locadora locadora)
        {
            if (!locadora.TiposEquipamento.Any())
            {
                Console.WriteLine("Nenhum tipo de equipamento cadastrado.");
                return;
            }

            Console.Write("Digite o ID do tipo (ou 0 para listar todos): ");
            if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("ID inválido."); return; }

            var lista = id == 0
                ? locadora.TiposEquipamento
                : locadora.TiposEquipamento.Where(t => t.Id == id).ToList();

            if (!lista.Any())
            {
                Console.WriteLine("Tipo não encontrado.");
                return;
            }

            foreach (var tipo in lista)
            {
                Console.WriteLine($"\n[Tipo #{tipo.Id}] {tipo.Descricao} - Diária: {tipo.ValorDiaria:C} | Disponíveis p/ locação: {tipo.ContarDisponiveis()}");
                if (!tipo.TodosItens.Any())
                {
                    Console.WriteLine("  (Nenhum item cadastrado neste tipo)");
                }
                else
                {
                    foreach (var item in tipo.TodosItens)
                        Console.WriteLine($"  - {item}");
                }
            }
        }

        static void CadastrarEquipamento(Locadora locadora)
        {
            Console.Write("ID do tipo de equipamento: ");
            if (!int.TryParse(Console.ReadLine(), out int idTipo)) { Console.WriteLine("ID inválido."); return; }

            Console.Write("Número de patrimônio do item: ");
            if (!int.TryParse(Console.ReadLine(), out int patrimonio)) { Console.WriteLine("Patrimônio inválido."); return; }

            Console.Write("O equipamento está avariado? (S/N): ");
            bool avariado = (Console.ReadLine()?.Trim().ToUpper() == "S");

            var resultado = locadora.CadastrarEquipamento(idTipo, patrimonio, avariado);
            Console.WriteLine(resultado.Mensagem);
        }

        static void RegistrarContrato(Locadora locadora)
        {
            if (!locadora.TiposEquipamento.Any())
            {
                Console.WriteLine("Cadastre pelo menos um tipo de equipamento antes de criar contratos.");
                return;
            }

            Console.Write("Data de saída (dd/MM/aaaa): ");
            if (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime saida))
            {
                Console.WriteLine("Data de saída inválida.");
                return;
            }

            Console.Write("Data de retorno (dd/MM/aaaa): ");
            if (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime retorno) || retorno < saida)
            {
                Console.WriteLine("Data de retorno inválida (deve ser igual ou posterior à saída).");
                return;
            }

            var itens = new List<(TipoEquipamento, int)>();

            while (true)
            {
                Console.Write("ID do tipo de equipamento a adicionar (ou 0 para finalizar itens): ");
                if (!int.TryParse(Console.ReadLine(), out int idTipo) || idTipo == 0)
                    break;

                var tipo = locadora.ConsultarTipoEquipamento(idTipo);
                if (tipo == null)
                {
                    Console.WriteLine("Tipo não encontrado.");
                    continue;
                }

                Console.Write($"Quantidade de '{tipo.Descricao}': ");
                if (!int.TryParse(Console.ReadLine(), out int qtd) || qtd <= 0)
                {
                    Console.WriteLine("Quantidade inválida.");
                    continue;
                }

                itens.Add((tipo, qtd));
            }

            if (!itens.Any())
            {
                Console.WriteLine("Contrato cancelado: nenhum item adicionado.");
                return;
            }

            var contrato = locadora.RegistrarContrato(saida, retorno, itens);
            Console.WriteLine($"Contrato #{contrato.Id} registrado com sucesso! Valor estimado: {contrato.CalcularValorTotal():C} ({contrato.CalcularDias()} diária(s)).");
        }

        static void ConsultarContratos(Locadora locadora)
        {
            var contratos = locadora.ConsultarContratos();
            if (!contratos.Any())
            {
                Console.WriteLine("Nenhum contrato registrado no momento.");
                return;
            }

            foreach (var c in contratos)
            {
                string status = c.Liberado ? "LIBERADO" : "AGUARDANDO LIBERAÇÃO";
                Console.WriteLine($"\n[Contrato #{c.Id}] {status} | Saída: {c.DataSaida:dd/MM/yyyy} | Retorno: {c.DataRetorno:dd/MM/yyyy} | Total: {c.CalcularValorTotal():C}");
                foreach (var item in c.ItensContratados)
                {
                    Console.WriteLine($"  - Tipo #{item.Tipo.Id} ({item.Tipo.Descricao}) | Qtd: {item.Quantidade} | Diária: {item.Tipo.ValorDiaria:C}");
                }
            }
        }

        static void LiberarContrato(Locadora locadora)
        {
            Console.Write("ID do contrato a liberar: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("ID inválido."); return; }

            var resultado = locadora.LiberarContrato(id);
            Console.WriteLine(resultado.Mensagem);
        }

        static void ConsultarContratosLiberados(Locadora locadora)
        {
            var liberados = locadora.ConsultarContratosLiberados();
            if (!liberados.Any())
            {
                Console.WriteLine("Nenhum contrato liberado no momento.");
                return;
            }

            foreach (var c in liberados)
            {
                Console.WriteLine($"\n[Contrato Liberado #{c.Id}] Saída: {c.DataSaida:dd/MM/yyyy} | Retorno: {c.DataRetorno:dd/MM/yyyy}");
                Console.WriteLine("  Itens na pilha (do topo para a base):");
                foreach (var eq in c.ItensLiberados)
                {
                    Console.WriteLine($"  - Patrimônio #{eq.IdPatrimonio} | Tipo: {eq.Tipo.Descricao}");
                }
            }
        }

        static void DevolverContrato(Locadora locadora)
        {
            Console.Write("ID do contrato liberado para devolução: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("ID inválido."); return; }

            var resultado = locadora.DevolverContrato(id, eq =>
            {
                Console.Write($"Conferência -> Patrimônio #{eq.IdPatrimonio} ({eq.Tipo.Descricao}) retornou avariado? (S/N): ");
                return Console.ReadLine()?.Trim().ToUpper() == "S";
            });

            Console.WriteLine(resultado.Mensagem);
            if (resultado.Sucesso)
            {
                Console.WriteLine($"Valor total devido pela locação: {resultado.ValorDevido:C}");
            }
        }
    }
}
