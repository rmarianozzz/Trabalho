    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.SqlClient;
    using Senai.TbApresentação.Modelos;
    using Senai.TbApresentação.Modelos.Enum;

    namespace Senai.TbApresentação.Repositorios
    {
        public class JogoRepositorio
        {
            private readonly string _connectionString;

            public JogoRepositorio(string connectionString)
            {
                _connectionString = connectionString;
            }

            public void CadastrarJogo(Jogo jogo)
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    var cmd = new SqlCommand("INSERT INTO Jogos (Nome, Preco, Genero) VALUES (@Nome, @Preco, @Genero)", conn);
                    cmd.Parameters.AddWithValue("@Nome", jogo.Nome);
                    cmd.Parameters.AddWithValue("@Preco", jogo.Preco);
                    cmd.Parameters.AddWithValue("@Genero", (int)jogo.Genero);
                    cmd.ExecuteNonQuery();
                }
            }

            public List<Jogo> ListarJogos()
            {
                var jogos = new List<Jogo>();
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    var cmd = new SqlCommand("SELECT Id, Nome, Preco, Genero FROM Jogos", conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            jogos.Add(new Jogo
                            {
                                Id = reader.GetInt32(0),
                                Nome = reader.GetString(1),
                                Preco = reader.GetDecimal(2),
                                Genero = (Genero)reader.GetInt32(3)
                            });
                        }
                    }
                }
                return jogos;
            }

            public Jogo BuscarPorId(int id)
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    var cmd = new SqlCommand("SELECT Id, Nome, Preco, Genero FROM Jogos WHERE Id=@Id", conn);
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Jogo
                            {
                                Id = reader.GetInt32(0),
                                Nome = reader.GetString(1),
                                Preco = reader.GetDecimal(2),
                                Genero = (Genero)reader.GetInt32(3)
                            };
                        }
                    }
                }
                return null;
            }
        }
    }
