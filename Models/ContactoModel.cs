using System.ComponentModel.DataAnnotations;

namespace GameShop.Models
{
    public class ContactoModel
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [Display(Name = "Nome")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O email é obrigatório.")]
        [EmailAddress(ErrorMessage = "Introduza um email válido.")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "O assunto é obrigatório.")]
        [Display(Name = "Assunto")]
        public string Assunto { get; set; }

        [Required(ErrorMessage = "A mensagem é obrigatória.")]
        [Display(Name = "Mensagem")]
        [DataType(DataType.MultilineText)]
        public string Mensagem { get; set; }
    }
}