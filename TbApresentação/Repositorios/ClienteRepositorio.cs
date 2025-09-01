using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Senai.TbApresentação.Modelos;

namespace Senai.TbApresentação.Repositorios
{
    public class ClienteRepositorio
    {
        private readonly string _connectionString;

        public ClienteRepositorio(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void CadastrarCliente(Cliente cliente)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO Clientes (Nome, Email, Telefone) VALUES (@Nome, @Email, @Telefone)", conn);
                cmd.Parameters.AddWithValue("@Nome", cliente.Nome);
                cmd.Parameters.AddWithValue("@Email", cliente.Email);
                cmd.Parameters.AddWithValue("@Telefone", cliente.Telefone ?? (object)DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public Cliente BuscarPorId(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT Id, Nome, Email, Telefone FROM Clientes WHERE Id=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Cliente
                        {
                            Id = reader.GetInt32(0),
                            Nome = reader.GetString(1),
                            Email = reader.GetString(2),
                            Telefone = reader.IsDBNull(3) ? null : reader.GetString(3)
                        };
                    }
                }
            }
            return null;
        }
    }
}
