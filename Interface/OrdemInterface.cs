using OrdemServicoModels;
using OrdemServicoService;
using OrdemOperacoes;


namespace OrdemInterface
{

    public class Menu
    {
        Operacoes operacao = new Operacoes();

        private string? setorAtual;

        public string Setor()
        {
            

            while(true) {

                Console.Clear();

                Console.WriteLine("Selecione o setor: ");
                Console.WriteLine(" ");
                Console.WriteLine("1 - Contabilidade");
                Console.WriteLine("2 - Fiscal");
                Console.WriteLine("3 - Departamento Pessoal");
                Console.WriteLine("4 - Legalização");
                Console.WriteLine("5 - Administrativo");
                Console.WriteLine("----------------------------");

                if(!short.TryParse(Console.ReadLine(), out short respostaSetor))
                {
                    Console.WriteLine("Setor inválido");
                    continue;
                }

                var setorEscolhido = Enum.GetName(typeof(Setor), respostaSetor);

                if(setorEscolhido == null)
                {
                    Console.WriteLine("Setor não existe");
                    Thread.Sleep(2500);
                    continue;
                }
                setorAtual = setorEscolhido;
                
                return setorEscolhido; 
                
            }
        }

       

        public void MostrarSetor()
        {
            
            if(string.IsNullOrWhiteSpace(setorAtual))
                return;

            Console.WriteLine($"------------------------{setorAtual}------------------------");
            Console.WriteLine("-------------------------------------------------------------");
        }

        public void Iniciar()
        {
            Console.Clear();

            Console.WriteLine("--------------- ORDEM DE SERVIÇO ----------------");
            MostrarSetor();
            Console.WriteLine("Preencha os campos:");
        }

         

        public void MenuPrincipal()
        {
            Console.Clear();
            if(string.IsNullOrWhiteSpace(setorAtual))
            {
                setorAtual = Setor();
            }

            while(true)
            {
                

                Console.Clear();

                MostrarSetor();

                Console.WriteLine("Selecione uma opção:");
                Console.WriteLine("1 - Criar Ordem");
                Console.WriteLine("2 - Editar Ordem");
                Console.WriteLine("3 - Listar Ordem");
                Console.WriteLine("4 - Excluir Ordem");


                if(!short.TryParse(Console.ReadLine(), out short resposta))
                {
                    Console.WriteLine("Valor inválido");
                    Thread.Sleep(3000);
                }

                switch(resposta)
                {
                    case 1:
                        MostrarCampos();
                        break;

                    case 2:
                        Edicao();
                        break;

                    case 3:
                        ListarOrdem();
                        break;

                    case 4:
                        Exclusao();
                        break;
                    
                    case 0:
                        return;

                    default:
                        Console.WriteLine("Opção inválida");
                        break;
                }

                

                Console.WriteLine("\nPressione ENTER para continuar");
                Console.ReadLine();
                

            }

        }

        public void MostrarCampos()
        {
            

            Ordem ordens = new Ordem();
            decimal valorServico;
            decimal valorDesconto;
            DateTime prazoInicio;
            DateTime prazoFinal;

            Console.Clear();


            Iniciar();

            ordens.Setor = setorAtual;

            Console.Write("Responsável pela Execução: ");
            ordens.ResponsavelExecucao = Console.ReadLine();  


            Console.Write("Código da Empresa: ");
            ordens.CodigoEmpresa = Console.ReadLine();

            Console.Write("Nome do Contato: ");
            ordens.NomeContato = Console.ReadLine();

            Console.Write("Telefone do Contato: ");
            ordens.TelefoneContato = Console.ReadLine();

            Console.Write("Email do Cliente: ");
            ordens.EmailCliente = Console.ReadLine();

            Console.Write("Tipo de Serviço: ");
            ordens.TipoServico = Console.ReadLine();

            Console.Write("Descrição do serviço: ");
            ordens.DescricaoServico = Console.ReadLine();

            Console.Write("Observações: ");
            ordens.Observacoes = Console.ReadLine();

            Console.Write("Forma de pagamento: ");
            ordens.FormaPagamento = Console.ReadLine();

            Console.Write("Prazo de abertura: ");
            while(!DateTime.TryParse(Console.ReadLine(), out prazoInicio))
            {
                Console.WriteLine("Formato de data incorreta, tente novamente");
            }
            ordens.PrazoAbertura = prazoInicio;

            Console.Write("Prazo de Entrega: ");
            while(!DateTime.TryParse(Console.ReadLine(), out prazoFinal))
            {
                Console.WriteLine("Formato de data incorreta, tente novamente");
            }
            ordens.PrazoEntrega = prazoFinal;

            Console.Write("Valor do Serviço: ");
            while(!decimal.TryParse(Console.ReadLine(), out valorServico))
            {
                Console.WriteLine("Valor incorreto, tente novamente");
            }
            ordens.ValorServico = valorServico;

            Console.Write("Valor de Desconto: ");
            while(!decimal.TryParse(Console.ReadLine(), out valorDesconto))
            {
                Console.WriteLine("Valor incorreto, tente novamente");
            }
            ordens.ValorDesconto = valorDesconto;

            if(operacao.Salvar(ordens))
                Console.WriteLine("Ordem salva com sucesso");
            else
                Console.WriteLine("Falha ao salvar ordem");

            
            

        }


        public void Edicao()
        {
            Console.Clear();

            string resposta;
            decimal valorServico;
            decimal valorDesconto;
            DateTime prazoInicio;
            DateTime prazoFinal;

            Console.WriteLine("-------------------------------------------------------------");

            if(operacao.Banco().Count == 0)
            {
                Console.WriteLine("Nenhuma ordem encontrada");
            }
            else
            {
                
            ListarOrdem();
            
                
            Console.WriteLine("Digite o ID da ordem que deseja alterar: ");
            Console.WriteLine("-------------------------------------------------------------");

            if(!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido");
                Thread.Sleep(3000);
                return;
            }
            if(!operacao.VerificaId(id))
            {
                Console.WriteLine("ID não encontrado");
                Thread.Sleep(3000);
                return;

            }
            Console.WriteLine("-------------------------------------------------------------");
            var novaOrdens = operacao.Banco()[id];
            var antigaOrdem = operacao.AntigaOrdem(id);
                

            ListarOrdemEspecifica(id);

            MostrarSetor();

            Console.WriteLine("-------------------------------------------------------------");
            Console.WriteLine("--------------- EDIÇÃO ----------------");
            Console.WriteLine("Preencha os campos:");
            Console.WriteLine("\n");

            Console.WriteLine("Deseja alterar o setor? (Sim/Não)");
            resposta = Console.ReadLine();

            if(resposta.ToLower() == "sim")
            {
                novaOrdens.Setor = Setor();
            }

            if(string.IsNullOrWhiteSpace(setorAtual))
            {
                setorAtual = Setor();
            }

            Console.Write("Responsável pela Execução: ");
            novaOrdens.ResponsavelExecucao = Console.ReadLine();  


            Console.Write("Código da Empresa: ");
            novaOrdens.CodigoEmpresa = Console.ReadLine();

            Console.Write("Nome do Contato: ");
            novaOrdens.NomeContato = Console.ReadLine();

            Console.Write("Telefone do Contato: ");
            novaOrdens.TelefoneContato = Console.ReadLine();

            Console.Write("Email do Cliente: ");
            novaOrdens.EmailCliente = Console.ReadLine();

            Console.Write("Tipo de Serviço: ");
            novaOrdens.TipoServico = Console.ReadLine();

            Console.Write("Descrição do serviço: ");
            novaOrdens.DescricaoServico = Console.ReadLine();

            Console.Write("Observações: ");
            novaOrdens.Observacoes = Console.ReadLine();

            Console.Write("Forma de pagamento: ");
            novaOrdens.FormaPagamento = Console.ReadLine();

            Console.Write("Prazo de abertura: ");
            while(!DateTime.TryParse(Console.ReadLine(), out prazoInicio))
            {
                Console.WriteLine("Formato de data incorreta, tente novamente");
            }
            novaOrdens.PrazoAbertura = prazoInicio;

            Console.Write("Prazo de Entrega: ");
            while (!DateTime.TryParse(Console.ReadLine(), out prazoFinal))
            {
                Console.WriteLine("Formato de data incorreta, tente novamente");
            }
            novaOrdens.PrazoEntrega = prazoFinal;

            Console.Write("Valor do Serviço: ");
            while(!decimal.TryParse(Console.ReadLine(), out valorServico))
            {
                Console.WriteLine("Valor incorreto, tente novamente");
            }
            novaOrdens.ValorServico = valorServico;

            Console.Write("Valor de Desconto: ");
            while(!decimal.TryParse(Console.ReadLine(), out valorDesconto))
            {
                Console.WriteLine("Valor incorreto, tente novamente");
            }
            novaOrdens.ValorDesconto = valorDesconto;

            if (operacao.Editar(id, novaOrdens))
            {
                Console.WriteLine("Ordem editada com sucesso");
                    
            }
            else
            {
                operacao.Editar(id, antigaOrdem);
                Console.WriteLine("Erro ao salvar edição");
            }
 
            }
            }

        

        public void Exclusao()
        {
            Console.Clear();

            string resposta;

            Console.WriteLine("Digite o ID da ordem que deseja excluir:");
            Console.WriteLine("----------------------------------------");

            if(!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválida");
                Thread.Sleep(2500);
                return;
            }
            if(!operacao.VerificaId(id))
            {
                Console.WriteLine("ID não encontrado");
                Thread.Sleep(2500);
                return;

            }

            Console.WriteLine("-------------------------------------------------------------");

            ListarOrdemEspecifica(id);

                Console.WriteLine("Deseja excluir essa ordem? (Sim/Nao)");
                resposta = Console.ReadLine().ToLower();

                if(resposta == "sim")
                {
                    operacao.Excluir(id);
                    Console.WriteLine("Ordem removida com sucesso");
                }
                else
                {
                    Console.WriteLine("Operacação cancelada");
                }
        }

        public void ListarOrdem()
        {

            var lista = operacao.Banco();
            
            if(lista.Count == 0)
            {
                Console.WriteLine("Nenhuma ordem encontrada");
                return;
            }
            else
            {
                foreach (var dado in lista)
                {
                    
                    Console.WriteLine($"ID: {dado.Key}"); 
                
                    Console.WriteLine($"Setor: {dado.Value.Setor}");
                    Console.WriteLine($"Tipo de serviço: {dado.Value.TipoServico}");
                    Console.WriteLine($"Descrição do serviço: {dado.Value.DescricaoServico}");
                    Console.WriteLine($"Responsável: {dado.Value.ResponsavelExecucao}");
                    Console.WriteLine($"Código da Empresa: {dado.Value.CodigoEmpresa}");
                    Console.WriteLine($"Nome do Contato: {dado.Value.NomeContato}");
                    Console.WriteLine($"Telefone do contato: {dado.Value.TelefoneContato}");
                    Console.WriteLine($"Email do cliente: {dado.Value.EmailCliente}");
                    Console.WriteLine($"Observações: {dado.Value.Observacoes}");
                    Console.WriteLine($"Valor do serviço: {dado.Value.ValorServico}");
                    Console.WriteLine($"Valor do desconto: {dado.Value.ValorDesconto}");
                    Console.WriteLine($"Forma de pagamento: {dado.Value.FormaPagamento}");
                    Console.WriteLine($"Prazo de abertura: {dado.Value.PrazoAbertura : dd/MM/yyyy}");
                    Console.WriteLine($"Prazo de entrega: {dado.Value.PrazoEntrega : dd/MM/yyyy}");

                    Console.WriteLine("-----------------------------------------------");
                    
                }
            }
        }

        public void ListarOrdemEspecifica(int id)
        {
            if(!operacao.VerificaId(id))
            {
                Console.WriteLine("Id não encontrado");
                return;
                
            }
            else
            {
                var lista = operacao.Banco()[id];
                    

                Console.WriteLine($"ID: {id}"); 
                
                Console.WriteLine($"Setor: {lista.Setor}");
                Console.WriteLine($"Tipo de serviço: {lista.TipoServico}");
                Console.WriteLine($"Descrição do serviço: {lista.DescricaoServico}");
                Console.WriteLine($"Responsável: {lista.ResponsavelExecucao}");
                Console.WriteLine($"Código da Empresa: {lista.CodigoEmpresa}");
                Console.WriteLine($"Nome do Contato: {lista.NomeContato}");
                Console.WriteLine($"Telefone do contato: {lista.TelefoneContato}");
                Console.WriteLine($"Email do cliente: {lista.EmailCliente}");
                Console.WriteLine($"Observações: {lista.Observacoes}");
                Console.WriteLine($"Valor do serviço: {lista.ValorServico}");
                Console.WriteLine($"Valor do desconto: {lista.ValorDesconto}");
                Console.WriteLine($"Forma de pagamento: {lista.FormaPagamento}");
                Console.WriteLine($"Prazo de abertura: {lista.PrazoAbertura : dd/MM/yyyy}");
                Console.WriteLine($"Prazo de entrega: {lista.PrazoEntrega : dd/MM/yyyy}");
            }
        }

        
        }
        



    }

    




