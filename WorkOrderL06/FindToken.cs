using System;
using static WorkOrderL06.Form1;

namespace WorkOrderL06
{
    public class FindToken: IDisposable
    {


        public FindToken()  // ✅ precisa ser PUBLIC
        {
        }


        /*************************************************************************************************************************/
        /*--- Busca o token através da Infa.WO_API.GetToken ---*/
        public RegResponseToken Find()
        {
            RegResponseToken regResponseToken = new RegResponseToken();

            using (GetToken getToken = new GetToken())
            {
                regResponseToken = getToken.TokenNow();
            }

            return regResponseToken;
        }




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
