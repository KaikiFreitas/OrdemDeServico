namespace OrdemServicoModels
{

    public enum Setor
    {
        Contabilidade = 1,
        Fiscal = 2,
        DepartamentoPessoal = 3,
        Legalizacao = 4,
        Administrativo = 5
    }

    public class Ordem
    {
        public string? Setor {get; set; }
        public string? ResponsavelExecucao {get; set ;}
        public string? CodigoEmpresa {get; set ;}
        public string? NomeContato {get; set ;}
        public string? TelefoneContato {get; set ;}
        public string? EmailCliente {get; set ;}
        public string? TipoServico {get; set ;}
        public string? DescricaoServico {get; set ;}
        public string? Observacoes {get; set ;}
        public string? FormaPagamento {get; set ;}
        public DateTime PrazoAbertura {get; set ;}
        public DateTime PrazoEntrega {get; set ;}
        public decimal ValorServico {get; set ;}
        public decimal ValorDesconto {get; set ;}

    }
}