using Microsoft.Data.Sqlite;
using System;
using System.Configuration;
using System.Threading.Tasks;


namespace WorkOrderL06
{
    public class InfoToken
    {
        /*************************************************************************************************************************/
        /*--- Busca o token no DB ---*/
        public RegToken GetToken()
        {
            RegToken regToken = new RegToken();
            regToken.Day = DateTime.MinValue;

            /*--- Realiza a consulta no MySQL ---*/

            #region [ Consulta no MySQL ]

            string connSerialControl = ConfigurationManager.AppSettings["connSerialControl"];

            string queryGetToken =  $"SELECT IdToken, DateReg, Token " +
                                    $"FROM l06_reg_token ";
            try
            {
                using (SqliteConnection Conexao = new SqliteConnection(connSerialControl))
                {
                    Conexao.Open();

                    try
                    {
                        using (SqliteCommand command = new SqliteCommand())
                        {
                            command.Connection = Conexao;
                            command.CommandText = queryGetToken;

                            var reader = command.ExecuteReader();
                            while (reader.Read())
                            {
                                regToken.IdToken = Int32.Parse(reader.GetValue(0).ToString());
                                regToken.Day = DateTime.Parse(reader.GetValue(1).ToString());
                                regToken.Token = reader.GetValue(1).ToString();
                            }
                        }

                        Conexao.Close();
                    }
                    catch (SqliteException ex)
                    {
                        try
                        {
                            Conexao.Close();
                        }
                        catch (SqliteException)
                        {
                            try
                            {
                                Conexao.Close();
                            }
                            catch (SqliteException)
                            {
                            }
                        }

                        if (ex.Message == "SQL logic error\r\nno such column: MAC")
                        {

                        }
                        else
                        {

                        }


                    }
                }
            }
            catch (SqliteException ex)
            {
                
                throw;
            }

            #endregion

            /*-----------------------------------------------------------------------------------------------------------------------*/


            return regToken;
        }

        /*************************************************************************************************************************/


        /*************************************************************************************************************************/
        /*--- Registra o novo Token no DB ---*/
        public string SetToken(RegToken regToken)
        {
            string resultado = string.Empty;

            /*--- Realiza a consulta no MySQL ---*/

            #region [ Consulta no MySQL ]

            string connString = ConfigurationManager.AppSettings["connSerialControl"];

            string queryUpdateToken = $"UPDATE l06_reg_token " +
                                    $"SET DateReg = '{regToken.Day.ToString("yyyy-MM-dd")}', Token = '{regToken.Token}' " +
                                    $"WHERE IdToken = {regToken.IdToken} ";
            try
            {
                using (SqliteConnection Conexao = new SqliteConnection(connString))
                {
                    Conexao.Open();

                    try
                    {
                        using (SqliteCommand command = new SqliteCommand())
                        {
                            command.Connection = Conexao;
                            command.CommandText = queryUpdateToken;

                            
                            command.ExecuteNonQueryAsync();
                            

                            Conexao.Close();

                            resultado = "OK";
                        }
                    }
                    catch (SqliteException ex)
                    {
                        

                        try
                        {
                            Conexao.Close();
                        }
                        catch (SqliteException)
                        {
                            try
                            {
                                Conexao.Close();
                            }
                            catch (SqliteException)
                            {
                            }
                        }

                  

                        resultado = ex.Message;
                    }
                }
            }
            catch (SqliteException ex)
            {
                
            }

            #endregion

            /*-----------------------------------------------------------------------------------------------------------------------*/


            return resultado;
        }

        /*************************************************************************************************************************/


        /*************************************************************************************************************************/
        /*--- Destructor ---*/
        ~InfoToken()
        {
            this.Dispose();
        }

        /*************************************************************************************************************************/


        /*************************************************************************************************************************/
        /*--- Dispose ---*/
        public void Dispose()
        {
            try
            {
                // release scarce resource here
            }
            finally
            {
                GC.SuppressFinalize(this);
            }
        }

        /*************************************************************************************************************************/
    }
}
