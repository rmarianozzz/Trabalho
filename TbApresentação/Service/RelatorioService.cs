using System;
using Senai.TbApresentação.Repositorios;

namespace Senai.TbApresentação.Service
{
    public class RelatorioService
    {
        private readonly CompraRepositorio _compraRepositorio;

        public RelatorioService(CompraRepositorio compraRepositorio)
        {
            _compraRepositorio = compraRepositorio;
        }

        public void ExibirJogosMaisVendidos()
        {
            var lista = _compraRepositorio.ObterJogosMaisVendidos();
            Console.WriteLine("=== Jogos Mais Vendidos ===");
            foreach (var item in lista)
            {
                Console.WriteLine($"{item.NomeJogo} - {item.Quantidade} vendas");
            }
        }
    }
}
