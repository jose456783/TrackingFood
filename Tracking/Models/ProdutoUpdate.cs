using System.ComponentModel.DataAnnotations;

namespace Tracking.Models
{
    public class ProdutoUpdate
    {


        [Required]
        public int Id { get; set; }
        [Required]
        public string DataRegistro { get; set; }
        [Required]
        public string NomeProduto { get; set; }
        [Required]
        public string NomeFornecedor { get; set; }
        [Required]
        public string OrgaoFiscalizador { get; set; }

    }
}

