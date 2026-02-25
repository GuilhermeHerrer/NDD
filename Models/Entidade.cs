using System.ComponentModel.DataAnnotations;
namespace NDD.Models
{
    public abstract class Entidade
    {
        [Key]
        public int Id { get; set; }
        public string RazaoSocial { get; set; }
        public string CNPJ { get; set; }
    }
    public class TerceiroSetor : Entidade
    {
        public string Nome { get; set; }
    }
    public class Empresa : Entidade
    {
        public int ISS { get; set; }
        public string RamoAtuacao { get; set; }
    }
}
