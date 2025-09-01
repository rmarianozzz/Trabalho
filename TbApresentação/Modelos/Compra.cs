using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Senai.TbApresentação.Modelos
{
    public class Compra
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public int JogoId { get; set; }
        public DateTime DataCompra { get; set; }
        public decimal Preco { get; set; }

        public override string ToString()
        {
            return $"Id: {Id}, ClienteId: {ClienteId}, JogoId: {JogoId}, DataCompra: {DataCompra.ToShortDateString()}, Preco: {Preco:C}";
        }
    }
}