using System;
using Senai.TbApresentação.Modelos;
using Senai.TbApresentação.Repositorios;

namespace Senai.TbApresentação.Service
{
    public class CompraService
    {
        private readonly CompraRepositorio _compraRepositorio;
        private readonly JogoRepositorio _jogoRepositorio;

        public CompraService(CompraRepositorio compraRepositorio, JogoRepositorio jogoRepositorio)
        {
            _compraRepositorio = compraRepositorio;
            _jogoRepositorio = jogoRepositorio;
        }

        public void RegistrarCompra(int clienteId, int jogoId)
        {
            var jogo = _jogoRepositorio.BuscarPorId(jogoId);
            if (jogo == null)
            {
                Console.WriteLine("Jogo não encontrado.");
                return;
            }

            var compra = new Compra
            {
                ClienteId = clienteId,
                JogoId = jogoId,
                Preco = jogo.Preco
            };

            _compraRepositorio.RegistrarCompra(compra);
            Console.WriteLine($"Compra registrada: {jogo.Nome} por R$ {jogo.Preco}");
        }
    }
}
