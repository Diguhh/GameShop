namespace GameShop.Models
{
    public class ItemCarrinho
    {
        public int JogoId { get; set; }
        public string Titulo { get; set; }
        public decimal Preco { get; set; }
        public string ImagemUrl { get; set; }
        public int Quantidade { get; set; }
    }
}