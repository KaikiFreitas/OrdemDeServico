using OrdemServicoModels;

namespace OrdemServicoService
{
    

public class ValidarCampos
{


    public bool ValidarTudo(Ordem ordem)
        {
            List<bool> validacao = new();

           validacao.Add(CamposObrigatorios(ordem));
           validacao.Add(Datas(ordem));
           validacao.Add(Valores(ordem));
           validacao.Add(ValidarEmail(ordem));
           validacao.Add(ValidarTelefone(ordem));

            return validacao.All(validacao => validacao == true);
        }

    public bool CamposObrigatorios(Ordem ordem) {

        bool valida = true;

        if (string.IsNullOrWhiteSpace(ordem.ResponsavelExecucao))
            {
                Console.WriteLine("Responsável pela execução deve ser preenchido");
                 valida = false;

            }


        if (string.IsNullOrWhiteSpace(ordem.CodigoEmpresa))
            {
                Console.WriteLine("Código da empresa deve ser preenchido.");
                 valida = false;

            }

        if (string.IsNullOrWhiteSpace(ordem.TelefoneContato) && string.IsNullOrWhiteSpace(ordem.EmailCliente))
            {
                Console.WriteLine("Telefone ou email devem ser preenchidos");
                 valida = false;
            }

        if (string.IsNullOrWhiteSpace(ordem.NomeContato))
            {
                Console.WriteLine("O nome do contato deve ser preenchido");
                 valida = false;

            }

        if(string.IsNullOrWhiteSpace(ordem.TipoServico))
            {
                Console.WriteLine("O tipo de serviço deve ser preenchido");
                 valida = false;
            }
        
        if(string.IsNullOrWhiteSpace(ordem.FormaPagamento))
            {
                Console.WriteLine("A forma de pagamento deve ser preenchido");
                valida = false;

            }

            return valida;
    }

    public bool Datas(Ordem data)
        {

            bool valida = true;

            if(data.PrazoAbertura > data.PrazoEntrega)
            {
                Console.WriteLine("Prazo de abertura não pode ser maior que o prazo de entrega.");
                valida = false;
            }

            return valida;
        }

    public bool Valores(Ordem valores)
        {
            bool valida = true;

            if(valores.ValorServico < 0)
            {
                Console.WriteLine("Valor do serviço não pode ser negativo");
                valida = false;
            }
            if(valores.ValorDesconto > valores.ValorServico)
            {
                Console.WriteLine("Valor do desconto não pode ser maior que o valor do serviço");
                valida = false;
            }

            return valida;
            
        }

    public bool ValidarEmail(Ordem email)
        {
            bool valida = true;

            if(!string.IsNullOrWhiteSpace(email.EmailCliente)) {
                if(!email.EmailCliente.Contains("@") || !email.EmailCliente.Contains("."))
                {
                    Console.WriteLine("Email está incorreto.");
                    valida = false;

                }
            
            }

            return valida;
        }

    public bool ValidarTelefone(Ordem telefone)
        {
            bool teste = true;

            if(!string.IsNullOrWhiteSpace(telefone.TelefoneContato)) {
                if(telefone.TelefoneContato.Length < 10)
                {
                    Console.WriteLine("O telefone para contato está incorreto");
                    teste = false;
                }

            }

            return teste;
        }


}



}
