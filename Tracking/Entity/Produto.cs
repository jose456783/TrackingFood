using Tracking.Models;

namespace Tracking.Entity
{
    public class Produto
    {
        public int Id { get; set; }
        public string ExternalId { get; set; }
        public DateOnly DataRegistro { get; set; }
        public string NomeProduto { get; set; }
        public string NomeFornecedor { get; set; }
        public string OrgaoFiscalizador { get; set; }

       
        public Produto(ProdutoRastreabilidade produto)
        {
                var randon = new Random();
                ExternalId = "cus" + randon.Next(99999);
                DataRegistro = produto.DataRegistro;
                NomeProduto = produto.NomeProduto;
                NomeFornecedor = produto.NomeFornecedor;
                OrgaoFiscalizador = produto.OrgaoFiscalizador;

        }

        public Produto()
        {

        }

    }
}



