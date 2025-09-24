using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thaina
{
    class Program
    {
        static void Main(string[] args)
        {
            Pessoa[] fila = new Pessoa[15];
            int tamanhoFila = 0;
            string opcao = "";

            Console.WriteLine("\n--- Bem-vindo(a) ao Sistema de Fila de Pacientes! ---\n");

            while (opcao != "Q")
            {
                Console.WriteLine("\n      MENU PRINCIPAL      ");
                Console.WriteLine("------------------------------");
                Console.WriteLine(" 1 - Cadastrar paciente      ");
                Console.WriteLine(" 2 - Listar pacientes        ");
                Console.WriteLine(" 3 - Atender próximo paciente ");
                Console.WriteLine(" 4 - Alterar dados do paciente");
                Console.WriteLine(" Q - Sair                    ");
                Console.WriteLine("------------------------------");

                Console.Write("\nEscolha uma opção: ");
                opcao = Console.ReadLine().ToUpper();

                switch (opcao)
                {
                    case "1":
                        if (tamanhoFila < 15)
                        {
                            Pessoa novoPaciente = new Pessoa();
                            novoPaciente.Dados();

                            if (string.IsNullOrWhiteSpace(novoPaciente.nome))
                            {
                                Console.WriteLine("Nome do paciente não pode ser vazio. Cadastro cancelado.");
                                continue;
                            }

                            if (novoPaciente.Pref)
                            {
                                for (int i = tamanhoFila; i > 0; i--)
                                    fila[i] = fila[i - 1];
                                fila[0] = novoPaciente;
                            }
                            else
                            {
                                fila[tamanhoFila] = novoPaciente;
                            }

                            tamanhoFila++;
                            Console.WriteLine($"\nPaciente '{novoPaciente.nome}' cadastrado com sucesso!");
                        }
                        else
                        {
                            Console.WriteLine("\nERRO: A fila está cheia. Não é possível cadastrar novos pacientes.");
                        }
                        break;

                    case "2":
                        Console.WriteLine("\n--- Lista de Pacientes na Fila ---\n");
                        if (tamanhoFila == 0)
                        {
                            Console.WriteLine("A fila está vazia.");
                        }
                        else
                        {
                            for (int i = 0; i < tamanhoFila; i++)
                            {
                                string status = fila[i].Pref ? " (PREFERENCIAL)" : "";
                                Console.WriteLine($"{i + 1} - {fila[i].nome}{status}");
                            }
                        }
                        break;

                    case "3":
                        if (tamanhoFila > 0)
                        {
                            Console.WriteLine($"\nAtendendo: {fila[0].nome}");

                            for (int i = 0; i < tamanhoFila - 1; i++)
                                fila[i] = fila[i + 1];

                            fila[tamanhoFila - 1] = null;
                            tamanhoFila--;
                            Console.WriteLine("Atendimento concluído.");
                        }
                        else
                        {
                            Console.WriteLine("\nERRO: A fila está vazia. Não há pacientes para atender.");
                        }
                        break;

                    case "4":
                        if (tamanhoFila > 0)
                        {
                            Console.Write("\nDigite o nome do paciente que deseja alterar: ");
                            string nomeBusca = Console.ReadLine();
                            bool encontrado = false;

                            for (int i = 0; i < tamanhoFila; i++)
                            {
                                if (fila[i].nome.Equals(nomeBusca, StringComparison.OrdinalIgnoreCase))
                                {
                                    Console.WriteLine($"\nPaciente '{fila[i].nome}' encontrado. Digite os novos dados:");
                                    bool eraPref = fila[i].Pref;
                                    fila[i].Dados();
                                    encontrado = true;
                                    Console.WriteLine("\nDados do paciente alterados com sucesso!");

                                    if (fila[i].Pref && !eraPref)
                                    {
                                        Pessoa pacienteAlterado = fila[i];
                                        for (int j = i; j < tamanhoFila - 1; j++)
                                        {
                                            fila[j] = fila[j + 1];
                                        }
                                        fila[tamanhoFila - 1] = null;
                                        for (int j = tamanhoFila - 1; j > 0; j--)
                                        {
                                            fila[j] = fila[j - 1];
                                        }
                                        fila[0] = pacienteAlterado;
                                    }
                                    else if (!fila[i].Pref && eraPref)
                                    {
                                        Pessoa pacienteAlterado = fila[i];
                                        for (int j = i; j < tamanhoFila - 1; j++)
                                        {
                                            fila[j] = fila[j + 1];
                                        }
                                        fila[tamanhoFila - 1] = pacienteAlterado;
                                    }
                                    break;
                                }
                            }

                            if (!encontrado)
                            {
                                Console.WriteLine("\nPaciente não encontrado.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("\nERRO: A fila está vazia.");
                        }
                        break;

                    case "Q":
                        Console.WriteLine("\nEncerrando o sistema. Até mais!");
                        break;

                    default:
                        Console.WriteLine("\nOpção inválida. Por favor, escolha uma opção do menu.");
                        break;
                }
            }
        }
    }
}