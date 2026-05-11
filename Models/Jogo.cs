using System.ComponentModel.DataAnnotations;

namespace JOGO_MVC.Models
{
    public class Jogos
    {
        public int Id { get; set; }

        [Required]
        public string? Titulo { get; set; }

        [Required]
        public string? Descricao { get; set; }

        [Required]
        [Range(0,10)]
        public decimal Nota { get; set; }

        [Required]
        public int Ano { get; set; }

        [Required]
        public string? Comentario { get; set; }

        [Required]
        public decimal Preco { get; set; }

        [Required]
        public string? Desenvolvedor { get; set; }

        [Required]
        public string? Plataforma { get; set; }

        [Required]
        public string? Idioma { get; set; }

        public decimal TamanhoGB { get; set; }
    }
}