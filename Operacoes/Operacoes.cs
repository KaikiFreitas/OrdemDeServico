using OrdemServicoModels;
using OrdemServicoService;



namespace OrdemOperacoes
{
    

    public class Operacoes
    {
        private int Id = 1;

       public Dictionary<int, Ordem> BancoMemoria = new Dictionary<int, Ordem> {};

        ValidarCampos validar = new ValidarCampos();

        public Dictionary<int, Ordem> Banco()
        {
            return BancoMemoria;
        }

        public bool VerificaId(int id)
        {
            var existe = BancoMemoria.ContainsKey(id);
            if(existe)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    

        public bool Salvar(Ordem ordens)
        {

            var validacao = validar.ValidarTudo(ordens);
            if(validacao)
            {
                
                BancoMemoria.Add(Id++,ordens);
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool Editar(int id, Ordem novaOrdem)
        {
            if(!BancoMemoria.ContainsKey(id))
                return false;
            if(!validar.ValidarTudo(novaOrdem))
                return false;
            BancoMemoria[id] = novaOrdem;
            return true;
            
            
            
        }

        public bool Excluir(int id)
        {
            if(!BancoMemoria.ContainsKey(id)) {
                return false;
            }
            else { 
                BancoMemoria.Remove(id);
                return true;
            }

        }

        public Ordem AntigaOrdem(int id)
        {
            var bancoAntigo = BancoMemoria[id];

            return new Ordem
            {
                Setor = bancoAntigo.Setor,
                ResponsavelExecucao = bancoAntigo.ResponsavelExecucao,
                CodigoEmpresa = bancoAntigo.CodigoEmpresa,
                NomeContato = bancoAntigo.NomeContato,
                TelefoneContato = bancoAntigo.TelefoneContato,
                EmailCliente = bancoAntigo.EmailCliente,
                TipoServico = bancoAntigo.TipoServico,
                DescricaoServico = bancoAntigo.DescricaoServico,
                Observacoes = bancoAntigo.Observacoes,
                FormaPagamento = bancoAntigo.FormaPagamento,
                PrazoAbertura = bancoAntigo.PrazoAbertura,
                PrazoEntrega = bancoAntigo.PrazoEntrega,
                ValorServico = bancoAntigo.ValorServico,
                ValorDesconto = bancoAntigo.ValorDesconto
            };
        }
    }


}
