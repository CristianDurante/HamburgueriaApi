using HamburgueriaApi.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace HamburgueriaApi.Repositories
{
    public class Cliente
    {
        private readonly SqlConnection conexao;
        private readonly SqlCommand comando;

        public Cliente(string connectionString)
        {
            conexao = new SqlConnection(connectionString);
            comando = new SqlCommand
            {
                Connection = conexao
            };
        }

        public async Task AddAsync(Models.Cliente cliente)
        {
            using (conexao)
            {
                await conexao.OpenAsync();

                using (comando)
                {
                    comando.CommandText = "INSERT INTO Clientes (Nome, Telefone, Email, DataCadastro) VALUES (@Nome, @Telefone, @Email, @DataCadastro)";
                    
                    AdicionarParametros(cliente);
                    cliente.ClienteId = Convert.ToInt32(await comando.ExecuteScalarAsync());

                    await comando.ExecuteNonQueryAsync();
                }

            }
        }

        public async Task<List<Models.Cliente>> GetAllAsync()
        {
            List<Models.Cliente> clientes;
            clientes = new List<Models.Cliente>();

            using (conexao)
            {
                await conexao.OpenAsync();

                using (comando)
                {
                    comando.CommandText ="SELECT C.ClienteId, C.Nome, E.Rua, E.Numero, E.Bairro, C.Telefone " + 
                                        "FROM Clientes C " + 
                                        "INNER JOIN Enderecos E ON C.ClienteId = E.ClienteId";

                    SqlDataReader dr = await comando.ExecuteReaderAsync();

                    while (await dr.ReadAsync())
                    {
                        Models.Cliente cliente = new Models.Cliente();
                        Models.Endereco endereco = new Models.Endereco();

                        Mapper(cliente, endereco, dr);

                        cliente.endereco = endereco;

                        clientes.Add(cliente);
                    }
                }
            }

            return clientes;
        }


        private void Mapper(Models.Cliente cliente, Models.Endereco endereco, SqlDataReader dr)
        {
            cliente.ClienteId = (int)dr["ClienteId"];
            cliente.Nome = (string)dr["Nome"];
            endereco.Rua = (string)dr["Rua"];
            endereco.Numero = (string)dr["Numero"];
            endereco.Bairro = (string)dr["Bairro"];
            cliente.Telefone = (string)dr["Telefone"];
        }

        private void AdicionarParametros(Models.Cliente cliente)
        {
            comando.Parameters.Add(new SqlParameter("@Nome", System.Data.SqlDbType.NVarChar)).Value = cliente.Nome;
            comando.Parameters.Add(new SqlParameter("@Telefone", System.Data.SqlDbType.NVarChar)).Value = cliente.Telefone;
            comando.Parameters.Add(new SqlParameter("@Email", System.Data.SqlDbType.NVarChar)).Value = cliente.Email;
            comando.Parameters.Add(new SqlParameter("@DataCadastro", System.Data.SqlDbType.DateTime)).Value = cliente.DataCadastro;
        }

    }
}