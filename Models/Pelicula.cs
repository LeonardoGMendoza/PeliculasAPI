using System.ComponentModel.DataAnnotations;

namespace PeliculasAPI.Models
{
    public class Pelicula
    {
        [Required(ErrorMessage = "O titulo do filme é obrigatorio")]
        public string Titulo { get; set; }
        [Required(ErrorMessage = "O genero do filme é obrigatorio")]
        [MaxLength(50, ErrorMessage = "O tamanho do genero não pode excer 50")]
        public string Genero { get; set; }
        [Required]
        [Range(70, 600, ErrorMessage = "A duracao  deve ter entre 70 e 600 minutos")]
        public int Duracao { get; set; }
        

    }
}
