namespace RPGame.Models
{
    public class Personagem
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int Nivel { get; set; } = 1;

        public int ClasseId { get; set; }
        public Classe? Classe { get; set; }

        public int? ItemId { get; set; }
        public Item? Item { get; set; }
    }
}