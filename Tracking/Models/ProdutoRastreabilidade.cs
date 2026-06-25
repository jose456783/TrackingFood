using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tracking.Models
{
    [Table("ProdutoRastreabilidade")]
    public class ProdutoRastreabilidade
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public DateOnly DataRegistro { get; set; }
        [Required]
        public string NomeProduto { get; set; }
        [Required]
        public string NomeFornecedor { get; set; }
        [Required]
        public string OrgaoFiscalizador { get; set; }
         

    }
}
