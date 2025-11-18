namespace stock_dge.Models
{
    public class Sell
    {
        public int id { get; set; }
        public int id_user { get; set; }
        public int id_item { get; set; }
        public int qtd { get; set; }
        public string client { get; set; }
        public string date { get; set; }
    }
}
