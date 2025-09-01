using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Senai.TbApresentação.Modelos;

namespace Senai.TbApresentação.Repositorios
{
    public class CompraRepositorio
    {
        private readonly string _connectionString;

        public CompraRepositorio(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void RegistrarCompra(Compra compra)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"INSERT INTO Compras (ClienteId, JogoId, Preco) 
                                           VALUES (@ClienteId, @JogoId, @Preco)", conn);
                cmd.Parameters.AddWithValue("@ClienteId", compra.ClienteId);
                cmd.Parameters.AddWithValue("@JogoId", compra.JogoId);
                cmd.Parameters.AddWithValue("@Preco", compra.Preco);
                cmd.ExecuteNonQuery();
            }
        }

        public List<(string NomeJogo, int Quantidade)> ObterJogosMaisVendidos()
        {
            var lista = new List<(string, int)>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"SELECT J.Nome, COUNT(*) AS Quantidade
                                           FROM Compras C
                                           INNER JOIN Jogos J ON J.Id = C.JogoId
                                           GROUP BY J.Nome
                                           ORDER BY Quantidade DESC", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add((reader.GetString(0), reader.GetInt32(1)));
                    }
                }
            }
            return lista;
        }
    }
}
