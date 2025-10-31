using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;


namespace GestockTeste.DAL
{
    public class Conexao
    {
        public static SqlConnection con = new SqlConnection();
        public static string mensagem = "";
        public static string stringConexao = @"Data Source = localhost; Initial Catalog = GESTOKTESTE1; User ID = sa; Password = onofre/1998; Encrypt = False";

        public static SqlConnection Conectar()
        {
            mensagem = "";
            con.ConnectionString = stringConexao;
            try
            {
                if (con.State == System.Data.ConnectionState.Closed)
                {
                    con.Open();
                }
            }
            catch (Exception ex)
            {
                mensagem = "Erro ao conectar com o banco de dados" + ex.Message;
            }
            return con;
        }
        public static void Desconectar(SqlConnection con)
        {
            try
            {
                if (con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                mensagem = "Erro ao desconectar com o banco de dados" + ex.Message;
            }
        }
    }
}
