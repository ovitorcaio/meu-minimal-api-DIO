using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace meu_minimal_api.Domain.Entities
{
    public class Veiculo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Montadora { get; set; } = string.Empty;

        [Required]
        public int Ano { get; set; }

        [Required]
        public DateTime VigenciaInicial { get; set; }

        public DateTime? VigenciaFinal { get; set; }

        [StringLength(200)]
        public string? MotivoExclusao { get; set; }
    }
}