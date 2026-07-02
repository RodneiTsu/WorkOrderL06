using System;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static WorkOrderL06.Form1;


namespace WorkOrderL06
{
    class CheckDayToken : IDisposable
    {

        private static RegToken _cache;
        /*************************************************************************************************************************/
        /*--- Captura o Token ---*/
        public RegToken GetToken()
        {
            RegToken regToken = SearchToken();

            return regToken;
        }

        /*************************************************************************************************************************/


        /*************************************************************************************************************************/
        /*--- Captura o token do DB e verifica se pertence ao dia atual, caso, solicita um novo e salva no DB ---*/
        private RegToken SearchToken()
        {
            RegToken consulta = new RegToken();

            try
            {
                InfoToken infoToken = new InfoToken();

                consulta = infoToken.GetToken();

                // ✅ Validação segura (evita token inválido também)
                if (consulta == null ||
                    string.IsNullOrEmpty(consulta.Token) ||
                    consulta.Day.Date != DateTime.Now.Date)
                {
                    using (FindToken findToken = new FindToken())
                    {
                        RegResponseToken regResponseToken = findToken.Find();

                        if (regResponseToken != null &&
                            !string.IsNullOrEmpty(regResponseToken.access_token))
                        {
                            consulta = new RegToken
                            {
                                Day = DateTime.Now,
                                Token = regResponseToken.access_token
                            };

                            _ = infoToken.SetToken(consulta);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // ✅ IMPORTANTE: nunca deixar vazio em produção
                Console.WriteLine("Erro SearchToken: " + ex.Message);
            }

            return consulta;
        }

        /*************************************************************************************************************************/


        /*************************************************************************************************************************/
        /*--- Destructor ---*/
        ~CheckDayToken()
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
