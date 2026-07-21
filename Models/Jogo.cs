namespace GameShop.Models
{
    public class Jogo
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Plataforma { get; set; }
        public string Genero { get; set; }
        public decimal Preco { get; set; }
        public decimal? PrecoAntigo { get; set; }  // null se não estiver em promoção
        public string ImagemUrl { get; set; }

        public string Descricao { get; set; }
        public string Desenvolvedora { get; set; }
        public string Editora { get; set; }
        public string DataLancamento { get; set; }
        public string RequisitosMinimos { get; set; }
        public string RequisitosRecomendados { get; set; }
    }
}