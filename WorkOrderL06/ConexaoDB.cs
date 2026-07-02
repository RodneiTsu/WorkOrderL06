using System;
using System.Data;
using MySql.Data.MySqlClient;
using System.Configuration;

namespace WorkOrderL06
{
    public class ConexaoDB
    {
        // Singleton corrigido para Lazy Initialization (mais seguro para threads)
        private static readonly Lazy<ConexaoDB> _instancia = new Lazy<ConexaoDB>(() => new ConexaoDB());

        private ConexaoDB() { }

        public static ConexaoDB PegarInstancia()
        {
            return _instancia.Value;
        }

        public MySqlConnection PegarConexao()
        {
            string con = ConfigurationManager.AppSettings["connString"]?.ToString();
            if (string.IsNullOrEmpty(con))
            {
                throw new InvalidOperationException("A string de conexão 'connString' não foi encontrada no AppSettings.");
            }
            return new MySqlConnection(con);
        }

        public static string TestConexao()
        {
            try
            {
                using (MySqlConnection conexao = PegarInstancia().PegarConexao())
                {
                    conexao.Open();
                    return "Conexao OK";
                }
            }
            catch (MySqlException e)
            {
                return e.Message; // Retornar e.Message é mais limpo que o e.ToString() completo
            }
        }

        // Exemplo de método Carrega_Tabela aceitando parâmetros para segurança
        public static DataTable Carrega_Tabela(string cmstr, MySqlParameter[] parametros = null)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conexao = PegarInstancia().PegarConexao())
            {
                using (MySqlCommand cmd = new MySqlCommand(cmstr, conexao))
                {
                    if (parametros != null)
                    {
                        cmd.Parameters.AddRange(parametros);
                    }

                    conexao.Open();
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // CRUD genérico aceitando parâmetros
        public static void CRUD_tabela(string strCRUD, MySqlParameter[] parametros = null)
        {
            using (MySqlConnection conexao = PegarInstancia().PegarConexao())
            {
                using (MySqlCommand cmd = new MySqlCommand(strCRUD, conexao))
                {
                    if (parametros != null)
                    {
                        cmd.Parameters.AddRange(parametros);
                    }

                    conexao.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static int CRUDValor_tabela(string strCRUD, MySqlParameter[] parametros = null)
        {
            using (MySqlConnection conexao = PegarInstancia().PegarConexao())
            {
                using (MySqlCommand cmd = new MySqlCommand(strCRUD, conexao))
                {
                    if (parametros != null)
                    {
                        cmd.Parameters.AddRange(parametros);
                    }

                    conexao.Open();
                    object resultado = cmd.ExecuteScalar();
                    return resultado != null && resultado != DBNull.Value ? Convert.ToInt32(resultado) : 0;
                }
            }
        }

        public static int CRUDU_ID_tabela(string strCRUD, MySqlParameter[] parametros = null)
        {
            using (MySqlConnection conexao = PegarInstancia().PegarConexao())
            {
                using (MySqlCommand cmd = new MySqlCommand(strCRUD, conexao))
                {
                    if (parametros != null)
                    {
                        cmd.Parameters.AddRange(parametros);
                    }

                    conexao.Open();
                    cmd.ExecuteNonQuery();
                    return Convert.ToInt32(cmd.LastInsertedId);
                }
            }
        }

        public static string CRUDCampo_tabela(string strCRUD, MySqlParameter[] parametros = null)
        {
            using (MySqlConnection conexao = PegarInstancia().PegarConexao())
            {
                using (MySqlCommand cmd = new MySqlCommand(strCRUD, conexao))
                {
                    if (parametros != null)
                    {
                        cmd.Parameters.AddRange(parametros);
                    }

                    conexao.Open();
                    object resultado = cmd.ExecuteScalar();
                    return resultado?.ToString() ?? string.Empty;
                }
            }
        }
    }
}