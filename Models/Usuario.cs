using System.ComponentModel.DataAnnotations;
namespace NDD.Models
{
    public enum TipoPlano
    {
        Premium,
        Pro,
        Comum
    }
    public abstract class Usuario
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Nome { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        [Required, DataType(DataType.Password)]
        public string Senha { get; set; }
    }
    public class Cliente : Usuario
    {
        [Required] 
        [DataType(DataType.Date)]
        [Display(Name = "Data de Nascimento")]
        public DateTime DataNascimento { get; set; }
        [Display(Name = "Plano de Pagamento")]
        [Required(ErrorMessage = "Por favor, selecione um dos planos")]
        public TipoPlano PlanoPagamento { get; set; }
    }
    public class Gestor : Usuario
    {
        public string Empresa { get; set; }
        public string Cargo { get; set; }
    }
}
