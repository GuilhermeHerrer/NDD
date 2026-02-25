using System.ComponentModel.DataAnnotations;
namespace NDD.Models
{
    public enum TipoDoc
    {
        Contrato,
        Relatorio,
        Apresentacao,
        Outro
    }
    public enum TipoArquivo
    {
        JPG,
        PDF,
        PNG,
        MP4,
        MP3,
        DOCX,
    }
    public abstract class Documento 
    {
        [Key]
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Caminho { get; set; }
        public DateOnly DataCriacao { get; set; }
        public TipoDoc TipoDocumento { get; set; }
    }
    public class DocumentoTemp : Documento
    {
        public int TempoArmazenamento { get; set; }
    }
    public class DocumentoDef : Documento
    {
        public TipoArquivo TipoArquivo { get; set; }
    }
}
