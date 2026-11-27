using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkOrderL06
{

    public class SerialFileReader
    {
        public List<string> LerArquivoAtual()
        {
            string arquivo = Path.Combine(
                @"C:\JIO LASER SOFTWARE\debug\SaveFile",
                DateTime.Now.ToString("yyyyMMdd"),
                "SerialOut.txt");

            if (!File.Exists(arquivo))
                throw new Exception("Arquivo não encontrado:\r\n" + arquivo);

            return File.ReadAllLines(arquivo)
                       .Where(x => !string.IsNullOrWhiteSpace(x))
                       .Select(x => x.Trim())
                       .Distinct()
                       .ToList();
        }
    }

}
