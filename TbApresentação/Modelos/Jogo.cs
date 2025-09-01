using Senai.TbApresentação.Modelos.Enum; 

namespace Senai.TbApresentação.Modelos
{
    public class Jogo
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public Genero Genero { get; set; }  

        public override string ToString()
        {
            return $"Id: {Id}, Nome: {Nome}, Preco: {Preco:C}, Genero: {Genero}";
        }
    }
}
