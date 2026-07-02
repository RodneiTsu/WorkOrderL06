using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static WorkOrderL06.Form1;


namespace WorkOrderL06
{
    public class GetToken: IDisposable
    {
        /*************************************************************************************************************************/
        /*--- Solicita um novo Token para a API ---*/
        public RegResponseToken TokenNow()
        {
            var result = new RegResponseToken();

            /*--- Captura a URL do arquivo Appconfig ---*/

            string urlTokenAPI = ConfigurationManager.AppSettings["UrlTokenAPI"];

            /*-----------------------------------------------------------------------------------------------------------------------*/


            var httpWebRequest = (HttpWebRequest)WebRequest.Create($"{urlTokenAPI}");
            httpWebRequest.ContentType = "application/x-www-form-urlencoded";
            httpWebRequest.Method = "POST";          

            using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
            {

                string content = $"client_id=bipservice" +
                                    $"&client_secret=secret" +
                                    $"&grant_type=password" +
                                    $"&password=foxengl0623" +
                                    $"&scope=openid" +
                                    $"&username=foxengl06";

                streamWriter.Write(content);
            }

            try
            {
                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    var resultStr = streamReader.ReadToEnd();

                    result = JsonConvert.DeserializeObject<RegResponseToken>(resultStr);
                }
            }
            catch (Exception ex)
            {
               
            }

            return result;
        }

        /*************************************************************************************************************************/


        /*************************************************************************************************************************/
        /*--- Destructor ---*/
        ~GetToken()
        {
            Dispose();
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
