using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechMoveSystem.Models
{
    public class ServiceRequest
    {
        public int Id { get; set; }

        [Required]
        public int ContractId { get; set; }

        [ForeignKey("ContractId")]
        public Contract? Contract { get; set; }

        [Required]
        public string Description { get; set; }

        public decimal USD_Cost { get; set; }

        public decimal ExchangeRate { get; set; }

        public decimal LocalCostZAR { get; set; }

        public string Status { get; set; }
    }
}