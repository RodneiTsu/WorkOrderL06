using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;


namespace WorkOrderL06
{
    public partial class Form1 : Form
    {
        RegResponseToken result = new RegResponseToken();

        RegResponseWO regWOMB = null;
        RegResponseWO regWOIO = null;
        RegResponseWO regWOUS = null;
        RegResponseWO regWOLD = null;

        private FileSystemWatcher watcher;

        private string _dataWatcher = DateTime.Now.ToString("yyyyMMdd");

        private string PNMae_MB = string.Empty;
        private string PNFilha_IO = string.Empty;
        private string PNFilha_US = string.Empty;
        private string PNFilha_LD = string.Empty;

        private string caminhoFotos = ConfigurationManager.AppSettings["LaiserFotos"];
        public static string NomeArquivo = ConfigurationManager.AppSettings["NomeArquivo"];
        public static string CaminhoLaiser = ConfigurationManager.AppSettings["CaminhoLaiser"];
        private string CaminhoLaiserBK = ConfigurationManager.AppSettings["CaminhoLaiserBK"];
        private string CaminhoLaiserSF = ConfigurationManager.AppSettings["CaminhoLaiserSF"];

        private static readonly object _logLock = new object();

        private int qtdPCB = 0;
        private int qtdPCBFILHA = 0;

        private int posicao = 1220;

        private bool ImagemTexto = true;

        List<int> listIDP = new List<int>();

        List<int> listaIDP = new List<int>();


        private string CaminhoWork = Directory.GetCurrentDirectory();

        public Form1()
        {
            InitializeComponent();
            IniciarWatcher();
            CaminhoLaiser = Path.Combine(CaminhoLaiser, NomeArquivo);
            CaminhoLaiserBK = Path.Combine(CaminhoLaiserBK, NomeArquivo);

        }

        private void OnChanged(object sender, FileSystemEventArgs e)
        {
            try
            {
                Log($"Arquivo alterado: {e.FullPath}");
                Thread.Sleep(2000);
                AtualisaDB();
            }
            catch (Exception ex)
            {
                Log("Erro OnChanged: " + ex);
            }
        }

        private void AtualisaDB()
        {
            string caminhoSF = Path.Combine(CaminhoLaiserSF,DateTime.Now.ToString("yyyyMMdd"),NomeArquivo);
            if (AguardarArquivoLiberado(caminhoSF,60))
            {
                List<string> seriais = LerSeriaisArquivo();

                List<string> seriaisBK = LerSeriaisArquivoBK();
                    
                List<string> seriaisIguais = seriais
                    .Intersect(seriaisBK)
                    .ToList();

                List<SerialInfo> dados = ConsultarBanco(seriaisBK);

                int dadosQTD = dados.Count(x => x.StatusCode == 1);
                int IguaisBKQTD = seriaisIguais.Count;

               
                string sql = $@"update product set status_code = '2' WHERE Serial_Number IN
                        (
                            '{string.Join("','", seriaisIguais)}'
                        )";
                ConexaoDB.CRUD_tabela(sql);

                dados.Clear();

                dados = ConsultarBanco(seriaisBK);
                dadosQTD = dados.Count(x => x.StatusCode == 1);


                if (dadosQTD == 0)
                {
                    this.BeginInvoke(new Action(() =>
                    {
                        btnMudarFile(true);
                    }));
                }
                
            }
        }

        private List<SerialInfo> ConsultarBanco(List<string> seriais)
        {
            List<SerialInfo> lista =
                new List<SerialInfo>();

            if (seriais.Count == 0)
                return lista;

            string sql = $@"SELECT WorkOrder,Serial_Number,Status_Code
                            FROM product
                            WHERE Serial_Number IN
                            (
                                '{string.Join("','", seriais)}'
                            )
                            ORDER BY WorkOrder,
                                     Serial_Number";

            DataTable dt =
                ConexaoDB.Carrega_Tabela(sql);

            foreach (DataRow dr in dt.Rows)
            {
                lista.Add(new SerialInfo
                {
                    WorkOrder =
                        dr["WorkOrder"].ToString(),

                    SerialNumber =
                        dr["Serial_Number"].ToString(),

                    StatusCode =
                        Convert.ToInt32(
                            dr["Status_Code"])
                });
            }

            return lista;
        }


        private List<string> LerSeriaisArquivo()
        {
            string arquivo = Path.Combine(CaminhoLaiserSF,DateTime.Now.ToString("yyyyMMdd"),NomeArquivo);

            if (!File.Exists(arquivo))
            {
                MessageBox.Show(
                    "Arquivo não encontrado:\r\n" + arquivo);

                return new List<string>();
            }

            List<string> lista = new List<string>();

            foreach (string linha in File.ReadAllLines(arquivo))
            {
                if (string.IsNullOrWhiteSpace(linha))
                    continue;

                string[] partes = linha.Split(',');

                if (partes.Length > 0)
                {
                    if (partes[0].Length == 16 && partes[0].Substring(14, 2) == "MB")
                    {
                        string serial = partes[0].Trim();

                        if (!string.IsNullOrWhiteSpace(serial))
                            lista.Add(serial);
                    }
                }
            }

            return lista.Distinct().ToList();
        }

        private List<string> LerSeriaisArquivoBK()
        {
            //CaminhoLaiserBK

            if (!File.Exists(CaminhoLaiserBK))
            {
                MessageBox.Show(
                    "Arquivo não encontrado:\r\n" + CaminhoLaiserBK);

                return new List<string>();
            }

            List<string> lista = new List<string>();

            foreach (string linha in File.ReadAllLines(CaminhoLaiserBK))
            {
                if (string.IsNullOrWhiteSpace(linha))
                    continue;

                string[] partes = linha.Split(',');

                if (partes.Length > 0)
                {
                    if (partes[0].Length == 16 && partes[0].Substring(14, 2) == "MB")
                    {
                        string serial = partes[0].Trim();

                        if (!string.IsNullOrWhiteSpace(serial))
                            lista.Add(serial);
                    }
                }
            }

            return lista.Distinct().ToList();
        }

        private void IniciarWatcher()
        {
            string caminho = Path.Combine(
                             CaminhoLaiserSF,
                             DateTime.Now.ToString("yyyyMMdd"));
            try
            {

                if (!Directory.Exists(caminho))
                {
                    Directory.CreateDirectory(caminho);
                    Log($"Diretóri CRIADO: {caminho}");
                }

                watcher?.Dispose();

                watcher = new FileSystemWatcher
                {
                    Path = caminho,
                    Filter = "*.txt",
                    IncludeSubdirectories = false,
                    NotifyFilter =
                        NotifyFilters.FileName |
                        NotifyFilters.LastWrite |
                        NotifyFilters.Size,
                    InternalBufferSize = 64 * 1024
                };

                watcher.Changed += OnChanged;
               
                watcher.Error += OnWatcherError;

                watcher.EnableRaisingEvents = true;

                Log("Watcher iniciado com sucesso");
            }
            catch (Exception ex)
            {
                Log("Erro IniciarWatcher: " + ex);
            }
        }

        private async void OnWatcherError(object sender, ErrorEventArgs e)
        {
            Log($"Erro detectado no FileSystemWatcher: {e.GetException().Message}");

            // Desabilita o watcher corrompido
            if (watcher != null)
            {
                watcher.EnableRaisingEvents = false;
                watcher.Dispose();
                watcher = null;
            }

            // Loop de tentativa de reconexão
            

            // Reinicia o monitoramento
            IniciarWatcher();

            // Processa todos os arquivos que surgiram enquanto a rede esteve fora do ar
            
        }

        public static bool AguardarArquivoLiberado(string diretorio, int timeoutSegundos = 30)
        {
            //diretorio = Path.Combine(diretorio, DateTime.Now.ToString("yyyyMMdd"), NomeArquivo);

            DateTime limite = DateTime.Now.AddSeconds(timeoutSegundos);

            while (DateTime.Now < limite)
            {
                try
                {
                    using (FileStream fs = new FileStream(
                        diretorio,
                        FileMode.Open,
                        FileAccess.ReadWrite,
                        FileShare.None))
                    {
                        return true;
                    }
                }
                catch
                {
                    Thread.Sleep(1000);
                }
            }

            return false;
        }

        public static bool ArquivoFinalizado(string arquivo)
        {
            long tamanho1 = new FileInfo(arquivo).Length;
            Thread.Sleep(2000);
            long tamanho2 = new FileInfo(arquivo).Length;

            return tamanho1 == tamanho2;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            string urlTokenAPI = ConfigurationManager.AppSettings["UrlTokenAPI"];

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
                MessageBox.Show(ex.ToString());
            }
        }

        public RegResponseWO roda(string token, string workOrder)
        {
            RegResponseWO regResponseWO = new RegResponseWO();
            string urlToWO = ConfigurationManager.AppSettings["UrlServerAPI"];
            string WorkOrder = workOrder;
            var request = new RequestWO
            {
                workOrder = WorkOrder
            };

            var httpWebRequest1 = (HttpWebRequest)WebRequest.Create($"{urlToWO}/GetSerialsByWorkOrder?workOrder={WorkOrder}");
            httpWebRequest1.ContentType = "application/json";
            httpWebRequest1.Method = "POST";
            httpWebRequest1.Headers.Add("Authorization", $"Bearer {token}");

            httpWebRequest1.GetRequestStream();

            using (var streamWriter = new StreamWriter(httpWebRequest1.GetRequestStream()))
            {
                string json = JsonConvert.SerializeObject(request);
                streamWriter.Write(json);
            }

            var httpResponse = (HttpWebResponse)httpWebRequest1.GetResponse();
            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
            {
                var resultStr = streamReader.ReadToEnd();
                regResponseWO = JsonConvert.DeserializeObject<RegResponseWO>(resultStr);
            }
            return regResponseWO;
        }


        private void btnCarregarTXT_Click(object sender, EventArgs e)
        {
            if (!File.Exists(CaminhoLaiser))
            {
                using (File.Create(CaminhoLaiser))
                {
                }
                Log($"Arquivo criado: {CaminhoLaiser}");
            }

            if (AguardarArquivoLiberado(CaminhoLaiser, 60))
            {
                if (string.IsNullOrEmpty(txtWO_Number_Mae.Text))
                {
                    MessageBox.Show("Não existe WorkOrder !!!!");
                    btnCancelar();
                    return;
                }


                string conteudo = File.ReadAllText(CaminhoLaiser);


                if (string.IsNullOrEmpty(conteudo) || conteudo.All(char.IsWhiteSpace))
                {

                }
                else
                {
                    btnMudarFile(false);
                    timer2.Enabled = true;
                    timer3.Enabled = true;
                    pictureBox2.Visible = true;
                    string[] lconteudo = File.ReadAllLines(CaminhoLaiser);
                    MessageBox.Show("Existe um arquivo para ser processado pela Laiser, por favor aguarde finalizar o processo para gerar um novo arquivo !!!!");
                    txtListaScanner.Text += "Existe um arquivo para ser processado pela Laiser, por favor aguarde finalizar o processo para gerar um novo arquivo !!!!" + Environment.NewLine;
                    txtListaScanner.Text += $@"O arquivo da Leiser tem conteúdo!!!!" + Environment.NewLine;
                    txtListaScanner.Text += lconteudo[0] + Environment.NewLine;
                    txtListaScanner.SelectionStart = txtListaScanner.Text.Length;
                    txtListaScanner.ScrollToCaret();
                    return;
                }
                

                string SSNIGUAL = string.Empty;
                int linha = 0;
                int pcb = 1;

                string SN = string.Empty;
                string filha1 = string.Empty;
                string filha2 = string.Empty;
                string filhaSN1 = string.Empty;
                string filhaSN2 = string.Empty;
                string SKU_ = "";


                StringBuilder sbtxt = new StringBuilder();

                listaIDP.Clear();

                if (string.IsNullOrEmpty(PNFilha_LD) && string.IsNullOrEmpty(PNFilha_US) && string.IsNullOrEmpty(PNFilha_IO))
                {
                    string sqlio = $@"select p.idproduct,p.Serial_Number ,p.WorkOrder ,p.SKU,p.Product,p.MAC ";
                    sqlio += $@"From product p ";
                    sqlio += $@"where p.WorkOrder = '{txtWO_Number_Mae.Text}' and p.Status_Code = '0'";

                    DataTable dttxtMB = ConexaoDB.Carrega_Tabela(sqlio);

                    txtQtd_Mae_laser.Text = dttxtMB.Rows.Count.ToString();

                    if(dttxtMB.Rows.Count == 0 )
                    {
                        MessageBox.Show("Não existe registro para gerar o TXT !!!!");
                        btnCancelar();
                        return;

                    }



                    SKU_ = dttxtMB.Rows[0]["SKU"].ToString();
                    var panel = ConexaoDB.Carrega_Tabela($@"select ps.PNMae_MB_Painel ,ps.PNFilha_IO_Painel , ps.PNFilha_US_Painel ,ps.PNFilha_LD_Painel  from product_sku ps where ps.SKU ='{SKU_}'").Rows[0];


                    if (txtQtd_Mae_laser.Text == "0")
                    {
                        MessageBox.Show("Não existe registro para gerar o TXT !!!!");
                        btnCancelar();
                        return;
                    }

                    timer2.Enabled = true;
                    btnMudarFile(false);

                    int qtddigitado = Convert.ToInt16(txtQtdLote.Text);

                    foreach (DataRow dr in dttxtMB.Rows)
                    {
                        if ( dr["Serial_Number"].ToString().Substring(14,2)== "IO")
                        {
                            sbtxt.AppendLine(dr["Serial_Number"].ToString() + ",,," +
                            dr["SKU"].ToString() + ",,");
                        }
                        else
                        {
                            sbtxt.AppendLine(dr["Serial_Number"].ToString() + "," +
                            dr["Serial_Number"].ToString() + "," +
                            dr["Product"].ToString() + "," +
                            dr["SKU"].ToString() + ",," +
                            dr["MAC"].ToString());

                            sbtxt.AppendLine(dr["Serial_Number"].ToString().Substring(0, 8));
                            sbtxt.AppendLine(dr["Serial_Number"].ToString().Substring(8, 8));

                        }

                        listaIDP.Add((int)dr["idProduct"]);
                        linha++;

                        if (linha == (qtddigitado * 2))
                        {
                            break;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(PNFilha_IO))
                {
                    string sqlio = $@"select idproduct,Serial_Number ,WorkOrder ,SKU,Product,MAC,Filha_Serial_Number ,Filha_WorkOrder,Filha_Part_Number,Filha_Tipo ";
                    sqlio += $@"from product p inner join Product_filha pf ";
                    sqlio += $@"on p.idProduct =pf.ProductID ";
                    sqlio += $@"where p.WorkOrder = '{txtWO_Number_Mae.Text}' and p.Status_Code = '0'";

                    DataTable dttxtio = ConexaoDB.Carrega_Tabela(sqlio);

                    txtQtd_Mae_laser.Text = dttxtio.Rows.Count.ToString();

                    if (txtQtd_Mae_laser.Text == "0")
                    {
                        MessageBox.Show("Não existe registro para gerar o TXT !!!!");
                        btnCancelar();
                        return;
                    }

                    timer2.Enabled = true;
                    btnMudarFile(false);

                    SKU_ = dttxtio.Rows[0]["SKU"].ToString();
                    var panel = ConexaoDB.Carrega_Tabela($@"select ps.PNMae_MB_Painel ,ps.PNFilha_IO_Painel , ps.PNFilha_US_Painel ,ps.PNFilha_LD_Painel  from product_sku ps where ps.SKU ='{SKU_}'").Rows[0];

                    int qtddigitado = Convert.ToInt16(txtQtdLote.Text);

                    foreach (DataRow dr in dttxtio.Rows)
                    {
                        if (pcb < qtdPCB)
                        {
                            sbtxt.AppendLine(dr["Serial_Number"].ToString() + "," +
                                dr["Serial_Number"].ToString() + "," +
                                dr["Product"].ToString() + "," +
                                dr["SKU"].ToString() + ",," +
                                dr["MAC"].ToString());

                            sbtxt.AppendLine(dr["Serial_Number"].ToString().Substring(0, 8));
                            sbtxt.AppendLine(dr["Serial_Number"].ToString().Substring(8, 8));

                            filha1 += dr["Filha_Serial_Number"].ToString() + ",,," + dr["Filha_Part_Number"].ToString() + ",," + Environment.NewLine;
                            SN += dr["Serial_Number"].ToString() + Environment.NewLine;
                            filhaSN1 += dr["Filha_Serial_Number"].ToString() + Environment.NewLine;

                            listaIDP.Add((int)dr["idProduct"]);
                        }
                        else if (pcb == qtdPCB)
                        {
                            sbtxt.AppendLine(dr["Serial_Number"].ToString() + "," +
                               dr["Serial_Number"].ToString() + "," +
                               dr["Product"].ToString() + "," +
                               dr["SKU"].ToString() + ",," +
                               dr["MAC"].ToString());

                            sbtxt.AppendLine(dr["Serial_Number"].ToString().Substring(0, 8));
                            sbtxt.AppendLine(dr["Serial_Number"].ToString().Substring(8, 8));

                            filha1 += dr["Filha_Serial_Number"].ToString() + ",,," + dr["Filha_Part_Number"].ToString() + ",,";
                            SN += dr["Serial_Number"].ToString();
                            filhaSN1 += dr["Filha_Serial_Number"].ToString();

                            sbtxt.AppendLine(filha1);
                            if (panel["PNMae_MB_Painel"].ToString() == "1")
                            {
                                sbtxt.AppendLine(SN);
                            }
                            if (panel["PNFilha_IO_Painel"].ToString() == "1")
                            {
                                sbtxt.AppendLine(filhaSN1);
                            }
                            listaIDP.Add((int)dr["idProduct"]);

                            // Reseta para o próximo painel
                            filha1 = string.Empty;
                            SN = string.Empty;
                            filhaSN1 = string.Empty;
                            pcb = 0;
                        }

                        pcb++;
                        linha++;

                        if (linha == (qtddigitado * qtdPCB))
                        {
                            break;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(PNFilha_US))
                {
                    string sql = $@"SELECT p.idProduct,p.serial_number,p.workorder,p.sku,p.product,p.MAC, ";
                    sql += $@"GROUP_CONCAT(CASE WHEN pf.Filha_Serial_Number LIKE '%US' ";
                    sql += $@"THEN CONCAT(pf.Filha_Serial_Number, ',,,', pf.Filha_Part_Number, ',,') END) AS FILHA_US,";
                    sql += $@"GROUP_CONCAT(CASE WHEN pf.Filha_Serial_Number LIKE '%LD'";
                    sql += $@"THEN CONCAT(pf.Filha_Serial_Number, ',,,', pf.Filha_Part_Number, ',,') END) AS FILHA_LD ";
                    sql += $@"FROM product p ";
                    sql += $@"INNER JOIN product_filha pf ";
                    sql += $@"ON p.idProduct = pf.ProductID WHERE ";
                    sql += $@"p.WorkOrder = '{txtWO_Number_Mae.Text}' ";
                    sql += $@"AND p.status_Code = '0' ";
                    sql += $@"GROUP BY ";
                    sql += $@"p.idProduct,";
                    sql += $@"p.serial_number,";
                    sql += $@"p.workorder,";
                    sql += $@"p.sku,";
                    sql += $@"p.product,";
                    sql += $@"p.MAC ";
                    sql += $@"ORDER BY ";
                    sql += $@"p.idProduct;";

                    DataTable dttxt = ConexaoDB.Carrega_Tabela(sql);


                    txtQtd_Mae_laser.Text = dttxt.Rows.Count.ToString();

                    if (txtQtd_Mae_laser.Text == "0")
                    {
                        MessageBox.Show("Não existe registro para gerar o TXT !!!!");
                        return;
                    }

                    timer2.Enabled = true;
                    btnCarregarTXT.Enabled = false;

                    listaIDP.Clear();

                    int qtddigitado = Convert.ToInt16(txtQtdLote.Text);

                    SKU_ = dttxt.Rows[0]["SKU"].ToString();
                    var panel = ConexaoDB.Carrega_Tabela($@"select ps.PNMae_MB_Painel ,ps.PNFilha_IO_Painel , ps.PNFilha_US_Painel ,ps.PNFilha_LD_Painel  from product_sku ps where ps.SKU ='{SKU_}'").Rows[0];

                    foreach (DataRow dr in dttxt.Rows)
                    {
                        if (pcb < qtdPCB)
                        {
                            sbtxt.AppendLine(dr["Serial_Number"].ToString() + "," +
                                dr["Serial_Number"].ToString() + "," +
                                dr["Product"].ToString() + "," +
                                dr["SKU"].ToString() + ",," +
                                dr["MAC"].ToString());

                            sbtxt.AppendLine(dr["Serial_Number"].ToString().Substring(0, 8));
                            sbtxt.AppendLine(dr["Serial_Number"].ToString().Substring(8, 8));

                            filha1 += dr["FILHA_US"].ToString() + "\n";
                            filha2 += dr["FILHA_LD"].ToString() + "\n";
                            SN += dr["Serial_Number"].ToString() + "\n";
                            filhaSN1 += dr["FILHA_US"].ToString().Substring(0, 16) + "\n";
                            filhaSN2 += dr["FILHA_LD"].ToString().Substring(0, 16) + "\n";
                            listaIDP.Add((int)dr["idProduct"]);

                        }
                        else if (pcb == qtdPCB)
                        {
                            sbtxt.AppendLine(dr["Serial_Number"].ToString() + "," +
                               dr["Serial_Number"].ToString() + "," +
                               dr["Product"].ToString() + "," +
                               dr["SKU"].ToString() + ",," +
                               dr["MAC"].ToString());

                            sbtxt.AppendLine(dr["Serial_Number"].ToString().Substring(0, 8));
                            sbtxt.AppendLine(dr["Serial_Number"].ToString().Substring(8, 8));

                            filha1 += dr["FILHA_US"].ToString();
                            filha2 += dr["FILHA_LD"].ToString();
                            SN += dr["Serial_Number"].ToString();
                            filhaSN1 += dr["FILHA_US"].ToString().Substring(0, 16);
                            filhaSN2 += dr["FILHA_LD"].ToString().Substring(0, 16);
                            sbtxt.AppendLine(filha1);
                            sbtxt.AppendLine(filha2);

                            if (panel["PNMae_MB_Painel"].ToString() == "1")
                                sbtxt.AppendLine(SN);

                            if (panel["PNFilha_US_Painel"].ToString() == "1")
                                sbtxt.AppendLine(filhaSN1);

                            if (panel["PNFilha_LD_Painel"].ToString() == "1")
                                sbtxt.AppendLine(filhaSN2);

                            listaIDP.Add((int)dr["idProduct"]);

                            filha1 = string.Empty;
                            filha2 = string.Empty;
                            SN = string.Empty;
                            filhaSN1 = string.Empty;
                            filhaSN2 = string.Empty;
                            pcb = 0;
                        }

                        pcb++;
                        linha++;

                        if (linha == (qtddigitado * 2))
                        {
                            break;
                        }
                    }

                }

                try
                {
                    File.WriteAllText(CaminhoLaiser, sbtxt.ToString());
                    File.WriteAllText(CaminhoLaiserBK, sbtxt.ToString());

                    var parametros = listaIDP.ToList();

                    string sqlupdate = $@"UPDATE product SET status_code = '1' WHERE idProduct IN ({string.Join(",", parametros)})";
                    try
                    {
                        ConexaoDB.CRUD_tabela(sqlupdate);
                    }
                    catch (MySqlException erre)
                    {
                        MessageBox.Show($@"Erro ao atualiza DB");
                        txtListaScanner.Text += erre.ToString() + Environment.NewLine;
                        txtListaScanner.SelectionStart = txtListaScanner.Text.Length;
                        txtListaScanner.ScrollToCaret();
                    }

                    txtListaScanner.Text += "==============================================================" + Environment.NewLine;
                    txtListaScanner.Text += $@"Status - {listaIDP.Count} registros para Laiser realizar...." + Environment.NewLine;
                    txtListaScanner.SelectionStart = txtListaScanner.Text.Length;
                    txtListaScanner.ScrollToCaret();

                    txtWO_Number_Mae.Enabled = false;
                    txtWO_Number_Filha1.Enabled = false;
                    txtWO_Number_Filha2.Enabled = false;

                    timer3.Enabled = true;
                    pictureBox2.Visible = true;
                }
                catch (Exception)
                {
                    MessageBox.Show($@"Erro ao atualiza TXT");
                    txtListaScanner.Text += CaminhoLaiser;
                    txtListaScanner.SelectionStart = txtListaScanner.Text.Length;
                    txtListaScanner.ScrollToCaret();
                }
            }
        }



        private void txtModelo_PN_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private RegResponseWO CarregaWO(string _WO)
        {
            var token = result.Find();
            RegResponseWO reg = roda(token.access_token, _WO);
            return reg;
        }

        private bool CarregaMAE(string _WOM)
        {
            bool retorno = false;
            regWOMB = CarregaWO(_WOM);
            txtListaScanner.BringToFront();
            if (regWOMB == null)
            {
                MessageBox.Show("WorkOrder Mãe não encontrada !!!!");
                return retorno;
            }

            int totalMae = ConexaoDB.CRUDValor_tabela($@"select count(*) from Product where Workorder = '{regWOMB.WorkOrder}' and Status_Code='2'");
            txtQtd_Mae_laser.Text = ConexaoDB.CRUDValor_tabela($@"select count(*) from Product where Workorder = '{regWOMB.WorkOrder}' and Status_Code='0'").ToString();
            if (totalMae == regWOMB.Items.Count)
            {
                MessageBox.Show("WorkOrder Mãe já finalizada !!!!");
                return retorno;
            }

            txtSKU_Mae.Text = regWOMB.PartNumber;
            txtQtd_Mae.Text = regWOMB.Items.Count.ToString();

            Product_SKU product_SKU = new Product_SKU(regWOMB.PartNumber);

            if (product_SKU != null)
            {
                qtdPCB = product_SKU.QtdPCBLaser;
                qtdPCBFILHA = product_SKU.QtdFilhas;

                int qtdregistro = regWOMB.Items.Count;

                string maemodelo = string.Empty;
                string filhamodelo1 = string.Empty;
                string filhamodelo2 = string.Empty;
                string textoinformacao = string.Empty;

                if (string.IsNullOrEmpty(product_SKU.PNFilha_LD) && string.IsNullOrEmpty(product_SKU.PNFilha_US) && string.IsNullOrEmpty(product_SKU.PNFilha_IO) && string.IsNullOrEmpty(product_SKU.PNMae_MB))
                {
                    maemodelo = "Não vai MB";
                    filhamodelo1 = "PN";
                    textoinformacao = $@"Somente Painel: {product_SKU.QtdPCBLaser.ToString()}";
                }
                else if (string.IsNullOrEmpty(product_SKU.PNFilha_LD) && string.IsNullOrEmpty(product_SKU.PNFilha_US) && string.IsNullOrEmpty(product_SKU.PNFilha_IO))
                {
                    maemodelo = "MB";
                    txtPlaca1.Text = "MB";
                    filhamodelo1 = "";
                    filhamodelo2 = "";
                    textoinformacao = $@"Qtd por PCB : {product_SKU.QtdPCBLaser.ToString()} / Somente Placa Mãe : {maemodelo}";
                }
                else if (!string.IsNullOrEmpty(product_SKU.PNFilha_LD) && !string.IsNullOrEmpty(product_SKU.PNFilha_US))
                {
                    maemodelo = "MB";
                    filhamodelo1 = "US";
                    filhamodelo2 = "LD";
                    textoinformacao = $@"Qtd por PCB : {product_SKU.QtdPCBLaser.ToString()} / Mãe:{maemodelo} Filha: 1º-{filhamodelo1} 2º-{filhamodelo2}";
                    groupBox2.Visible = true;
                    groupBox3.Visible = true;
                    groupBox2.Enabled = true;
                    groupBox3.Enabled = true;
                    txtPlaca1.Text = "MB";
                    txtPlaca2.Text = "US";
                    txtPlaca3.Text = "LD";
                }
                else if (!string.IsNullOrEmpty(product_SKU.PNFilha_IO))
                {
                    maemodelo = "MB";
                    filhamodelo1 = "IO";
                    filhamodelo2 = "";
                    textoinformacao = $@"Qtd por PCB : {product_SKU.QtdPCBLaser.ToString()} / Mãe:{maemodelo} filha: {filhamodelo1}";
                    groupBox2.Visible = true;
                    txtPlaca1.Text = "MB";
                    txtPlaca2.Text = "IO";
                    txtPlaca3.Text = "";
                }



                PNMae_MB = product_SKU.PNMae_MB;
                PNFilha_IO = product_SKU.PNFilha_IO;
                PNFilha_LD = product_SKU.PNFilha_LD;
                PNFilha_US = product_SKU.PNFilha_US;

                txtInformacaoMae.Text += textoinformacao;

                txtListaScanner.Text += product_SKU.Product + Environment.NewLine;
                txtListaScanner.Text += product_SKU.SKU + Environment.NewLine;
                txtListaScanner.Text += product_SKU.Customer + Environment.NewLine;
                txtListaScanner.Text += product_SKU.QtdPCBLaser.ToString() + Environment.NewLine;
                txtListaScanner.Text += product_SKU.QtdFilhas.ToString() + Environment.NewLine;
                txtListaScanner.Text += product_SKU.PNMae_MB + Environment.NewLine;
                txtListaScanner.Text += product_SKU.PNFilha_IO + Environment.NewLine;
                txtListaScanner.Text += product_SKU.PNFilha_US + Environment.NewLine;
                txtListaScanner.Text += product_SKU.PNFilha_LD + Environment.NewLine;


                int ACHOP_S = ConexaoDB.CRUDValor_tabela($@"select ID from Product_SKU where SKU = '{regWOMB.PartNumber}'");

                if (ACHOP_S > 0)
                {
                    txtListaScanner.Text += "SKU Product_SKU cadastrado: " + regWOMB.PartNumber.ToString() + Environment.NewLine;
                }
                else
                {
                    MessageBox.Show("Precisa cadastrar SKU !!!!  -  " + regWOMB.PartNumber.ToString());
                    txtListaScanner.Text += "SKU Product_SKU incluir SKU: " + regWOMB.PartNumber.ToString() + Environment.NewLine;
                    return retorno;
                }

                StringBuilder sb = new StringBuilder();

                int contaREG = 0;
                int regMAX = 2000;
                int idRegistro = 0;

                int ACHOP = ConexaoDB.CRUDValor_tabela($@"select count(*) from product where Serial_Number = '{regWOMB.Items[qtdregistro - 1].SerialNumber}'");
                if (ACHOP > 0)
                {
                    //MessageBox.Show("Seriais ja incluido no Banco -> Product  -  " + regWOMB.PartNumber.ToString());
                    txtListaScanner.Text += "Seriais ja incluido no Banco -> Product" + Environment.NewLine;
                    retorno = true;
                    return retorno;
                }


                foreach (var item in regWOMB.Items)
                {
                    if (contaREG == 0)
                    {
                        sb.Append("INSERT INTO product");
                        sb.Append("(idProduct_SKU, Serial_Number, WorkOrder, SKU, Product, Customer,MAC, Status_Code, WorkStation) VALUES ");
                    }
                    else
                    {
                        sb.Append(",");
                    }
                    string gravaMAC = string.Empty;
                    if (item.MacAddress[0] != null)
                    {
                        gravaMAC = item.MacAddress[0].ToString().Trim();
                    }

                    sb.AppendFormat("('{0}','{1}','{2}','{3}','{4}','{5}','{6}','0','LAISER')",
                            product_SKU.ID,
                            item.SerialNumber,
                            regWOMB.WorkOrder,
                            regWOMB.PartNumber,
                            product_SKU.Product,
                            product_SKU.Customer,
                            gravaMAC);

                    // txtListaScanner.Text += item.SerialNumber + Environment.NewLine;

                    contaREG++;

                    if (contaREG == regMAX)
                    {
                        string sql = sb.ToString().TrimEnd();
                        ConexaoDB.CRUD_tabela(sql);
                        contaREG = 0;
                        sb.Clear();
                    }
                }

                if (contaREG > 0)
                {
                    string sql = sb.ToString().TrimEnd();
                    ConexaoDB.CRUD_tabela(sql);
                    sb.Clear();
                }

                txtListaScanner.Text += "Ultimo Registro :" + idRegistro.ToString();

                txtQtd_Mae_laser.Text = ConexaoDB.CRUDValor_tabela($@"select count(*) from product where WorkOrder = '{regWOMB.WorkOrder}' and Status_Code = '0'").ToString();
                txtQtd_Mae_texto.Text = ConexaoDB.CRUDValor_tabela($@"select count(*) from product where WorkOrder = '{regWOMB.WorkOrder}' and Status_Code = '1'").ToString();

                if (txtQtd_Mae_laser.Text == "0" && txtQtd_Mae_texto.Text == "0")
                {
                    txtListaScanner.Text += $@"    WOrkWorder já finalizada -> {txtWO_Number_Mae.Text}" + Environment.NewLine;
                    txtListaScanner.SelectionStart = txtListaScanner.Text.Length;
                    txtListaScanner.ScrollToCaret();
                    txtWO_Number_Mae.Focus();
                    return retorno;
                }
                int ACHOWO = ConexaoDB.CRUDValor_tabela($@"select count(*) from workorder where WO_Number = '{regWOMB.WorkOrder}'");

                if (ACHOWO > 0)
                {
                    txtListaScanner.Text += "WorkOrder Mãe já foi registrada: " + regWOMB.WorkOrder.ToString() + Environment.NewLine;
                }
                else
                {
                    ConexaoDB.CRUD_tabela($@"insert workorder ( WO_Number, WO_Qtd) values ('{regWOMB.WorkOrder}', {regWOMB.Items.Count()})");
                    txtListaScanner.Text += "Gravado WorkOrder: " + regWOMB.WorkOrder.ToString() + " Qtd:" + regWOMB.Items.Count().ToString() + Environment.NewLine; ;
                }
                return true;
            }
            return retorno;
        }

        private void CarregaFilhaIO(string _WOM)
        {
            regWOIO = CarregaWO(_WOM);
            int qtdFilha = regWOIO.Items.Count();
            txtQtd_Filha1.Text = qtdFilha.ToString();
            if (regWOIO == null)
            {
                MessageBox.Show("WorkOrder Mãe não encontrada !!!!");
                txtWO_Number_Filha1.Text = "";
                txtWO_Number_Filha1.Focus();
                return;
            }

            if (regWOIO.Items[0].SerialNumber.Substring(14, 2) != "IO")
            {
                MessageBox.Show("WorkOrder Mãe não encontrada com serial final IO  !!!!");
                txtWO_Number_Filha1.Text = "";
                txtWO_Number_Filha1.Focus();
                return;
            }

            if (regWOIO.PartNumber != PNFilha_IO)
            {
                MessageBox.Show("PartNumber diferrente do encontrado  !!!!");
                txtWO_Number_Filha1.Text = "";
                txtWO_Number_Filha1.Focus();
                return;
            }

            if (txtQtd_Filha1.Text != txtQtd_Mae.Text)
            {
                MessageBox.Show("Quantdade diferrente da MB encontrado  !!!!");
                txtWO_Number_Filha1.Text = "";
                txtWO_Number_Filha1.Focus();
                return;
            }

            txtQtd_Filha1.Text = regWOIO.Items.Count.ToString();

            int ACHOP_S = ConexaoDB.CRUDValor_tabela($@"select ID from Product_Filha where Filha_Serial_Number = '{regWOIO.Items[qtdFilha - 1].SerialNumber}'");

            if (ACHOP_S > 0)
            {
                txtListaScanner.Text += "Product_Filha cadastrado: " + regWOIO.PartNumber.ToString() + Environment.NewLine;
                return;
            }

            DataTable dtMB = ConexaoDB.Carrega_Tabela($@"select idProduct from product where workOrder='{txtWO_Number_Mae.Text}'");

            listIDP.Clear();
            foreach (DataRow dr in dtMB.Rows)
            {
                listIDP.Add(Convert.ToInt32(dr["idProduct"]));
            }

            StringBuilder sb = new StringBuilder();

            int contaREG = 0;
            int regMAX = 2000;
            int qtdRegistro = regWOIO.Items.Count();
            int listaREG = 0;

            foreach (var item in regWOIO.Items)
            {
                if (contaREG == 0)
                {
                    sb.Append("INSERT INTO product_Filha ");
                    sb.Append("(ProductID, Filha_Serial_Number,Filha_WorkOrder ,Filha_Part_Number, Filha_Tipo , Filha_Status_Code) VALUES ");
                }
                else
                {
                    sb.Append(",");
                }

                sb.AppendFormat("('{0}','{1}','{2}','{3}','IO','0')",
                        listIDP[listaREG],
                        item.SerialNumber,
                        regWOIO.WorkOrder,
                        regWOIO.PartNumber
                        );

                listaREG++;

                // txtListaScanner.Text += item.SerialNumber + Environment.NewLine;

                contaREG++;

                if (contaREG >= regMAX)
                {
                    string sql = sb.ToString().TrimEnd();
                    ConexaoDB.CRUD_tabela(sql);
                    contaREG = 0;
                    sb.Clear();
                }
            }

            if (contaREG > 0)
            {
                string sql = sb.ToString().TrimEnd();
                ConexaoDB.CRUD_tabela(sql);
                sb.Clear();
            }

            txtInformacaoMae.Text = "Wordem da filha OK ";
        }

        private void CarregaFilhaUS(string _WOM)
        {
            regWOUS = CarregaWO(_WOM);
            int qtdFilha = regWOUS.Items.Count();
            txtQtd_Filha1.Text = qtdFilha.ToString();
            if (regWOUS == null)
            {
                MessageBox.Show("WorkOrder Mãe não encontrada !!!!");
                txtWO_Number_Filha1.Text = "";
                txtWO_Number_Filha1.Focus();
                return;
            }

            if (regWOUS.Items[0].SerialNumber.Substring(14, 2) != "US")
            {
                MessageBox.Show("WorkOrder Mãe não encontrada com serial final US  !!!!");
                txtWO_Number_Filha1.Text = "";
                txtWO_Number_Filha1.Focus();
                return;
            }

            if (regWOUS.PartNumber != PNFilha_US)
            {
                MessageBox.Show("PartNumber diferrente do encontrado  !!!!");
                txtWO_Number_Filha1.Text = "";
                txtWO_Number_Filha1.Focus();
                return;
            }

            if (txtQtd_Filha1.Text != txtQtd_Mae.Text)
            {
                MessageBox.Show("Quantdade diferrente da MB encontrado  !!!!");
                txtWO_Number_Filha1.Text = "";
                txtWO_Number_Filha1.Focus();
                return;
            }


            int ACHOP_S = ConexaoDB.CRUDValor_tabela($@"select ID from Product_Filha where Filha_Serial_Number = '{regWOUS.Items[qtdFilha - 1].SerialNumber}'");

            if (ACHOP_S > 0)
            {
                txtListaScanner.Text += "Product_Filha cadastrado: " + regWOUS.PartNumber.ToString() + Environment.NewLine;
                return;
            }

            DataTable dtMB = ConexaoDB.Carrega_Tabela($@"select idProduct from product where workOrder='{txtWO_Number_Mae.Text}'");

            listIDP.Clear();
            foreach (DataRow dr in dtMB.Rows)
            {
                listIDP.Add(Convert.ToInt32(dr["idProduct"]));
            }


            StringBuilder sb = new StringBuilder();

            int contaREG = 0;
            int regMAX = 2000;
            int qtdRegistro = regWOUS.Items.Count();

            int listaREG = 0;

            foreach (var item in regWOUS.Items)
            {
                if (contaREG == 0)
                {
                    sb.Append("INSERT INTO product_Filha ");
                    sb.Append("(ProductID, Filha_Serial_Number, Filha_WorkOrder , Filha_Part_Number, Filha_Tipo , Filha_Status_Code) VALUES ");
                }
                else
                {
                    sb.Append(",");
                }

                sb.AppendFormat("('{0}','{1}','{2}','{3}','LD','0')",
                        listIDP[listaREG],
                        item.SerialNumber,
                        regWOUS.WorkOrder,
                        regWOUS.PartNumber
                        );

                listaREG++;

                // txtListaScanner.Text += item.SerialNumber + Environment.NewLine;

                contaREG++;

                if (contaREG >= regMAX)
                {
                    string sql = sb.ToString().TrimEnd();
                    ConexaoDB.CRUD_tabela(sql);
                    contaREG = 0;
                    sb.Clear();
                }
            }

            if (contaREG > 0)
            {
                string sql = sb.ToString().TrimEnd();
                ConexaoDB.CRUD_tabela(sql);
                sb.Clear();
            }
            txtInformacaoMae.Text = "Wordem da filha OK ";
        }

        private void CarregaFilhaLD(string _WOM)
        {
            regWOLD = CarregaWO(_WOM);
            int qtdFilha = regWOLD.Items.Count();
            txtQtd_Filha2.Text = qtdFilha.ToString();
            if (regWOLD == null)
            {
                MessageBox.Show("WorkOrder Mãe não encontrada !!!!");
                txtWO_Number_Filha2.Text = "";
                txtWO_Number_Filha2.Focus();
                return;
            }

            if (regWOLD.Items[0].SerialNumber.Substring(14, 2) != "LD")
            {
                MessageBox.Show("WorkOrder filha não encontrada com serial final LD  !!!!");
                txtWO_Number_Filha2.Text = "";
                txtWO_Number_Filha2.Focus();
                return;
            }

            if (regWOLD.PartNumber != PNFilha_LD)
            {
                MessageBox.Show("PartNumber diferrente do encontrado  !!!!");
                txtWO_Number_Filha2.Text = "";
                txtWO_Number_Filha2.Focus();
                return;
            }

            if (txtQtd_Filha2.Text != txtQtd_Mae.Text)
            {
                MessageBox.Show("Quantdade diferrente da MB encontrado  !!!!");
                txtWO_Number_Filha2.Text = "";
                txtWO_Number_Filha2.Focus();
                return;
            }

            int ACHOP_S = ConexaoDB.CRUDValor_tabela($@"select ID from Product_Filha where Filha_Serial_Number = '{regWOLD.Items[qtdFilha - 1].SerialNumber}'");

            if (ACHOP_S > 0)
            {
                txtListaScanner.Text += "Product_Filha cadastrado: " + regWOLD.PartNumber.ToString() + Environment.NewLine;
                return;
            }

            DataTable dtMB = ConexaoDB.Carrega_Tabela($@"select idProduct from product where workOrder='{txtWO_Number_Mae.Text}'");

            listIDP.Clear();
            foreach (DataRow dr in dtMB.Rows)
            {
                listIDP.Add(Convert.ToInt32(dr["idProduct"]));
            }

            StringBuilder sb = new StringBuilder();

            int contaREG = 0;
            int regMAX = 2000;
            int qtdRegistro = regWOLD.Items.Count();
            int listaREG = 0;

            foreach (var item in regWOLD.Items)
            {
                if (contaREG == 0)
                {
                    sb.Append("INSERT INTO product_Filha ");
                    sb.Append("(ProductID, Filha_Serial_Number, Filha_WorkOrder , Filha_Part_Number, Filha_Tipo , Filha_Status_Code) VALUES ");
                }
                else
                {
                    sb.Append(",");
                }

                sb.AppendFormat("('{0}','{1}','{2}','{3}','LD','0')",
                        listIDP[listaREG],
                        item.SerialNumber,
                        regWOLD.WorkOrder,
                        regWOLD.PartNumber
                        );

                listaREG++;

                //  txtListaScanner.Text += item.SerialNumber + Environment.NewLine;

                contaREG++;

                if (contaREG >= regMAX)
                {
                    string sql = sb.ToString().TrimEnd();
                    ConexaoDB.CRUD_tabela(sql);
                    contaREG = 0;
                    sb.Clear();
                }
            }

            if (contaREG > 0)
            {
                string sql = sb.ToString().TrimEnd();
                ConexaoDB.CRUD_tabela(sql);
                sb.Clear();
            }
            txtInformacaoMae.Text = "Wordem da filha OK ";
        }

        private void txtWO_Number_Mae_KeyUp(object sender, KeyEventArgs e)
        {
            
            if (e.KeyCode == Keys.Enter)
            {
                if (txtWO_Number_Mae.Text.Length == 14)
                {
                    txtListaScanner.Text = string.Empty;
                    if (string.IsNullOrEmpty(txtWO_Number_Mae.Text))
                    {
                        MessageBox.Show("Não existe WorkOrder !!!!");
                        return;
                    }
                    if (CarregaMAE(txtWO_Number_Mae.Text) == false)
                    {
                        txtWO_Number_Mae.Text = "";
                        txtWO_Number_Mae.Focus();
                        return;
                    }
                    CarregaFoto();
                    txtPN_Mae.Text = "";
                    txtPN_Mae.Focus();
                }
                else
                {
                    MessageBox.Show("Tem que ter 14 caracteres !!!!");
                    return;
                }
            }
        }

        public class RequestWO
        {
            public string workOrder { get; set; }
        }

        public class RegResponseToken
        {
            public string access_token { get; set; }
            public int expires_in { get; set; }
            public string token_type { get; set; }

            public RegResponseToken Find()
            {
                RegResponseToken regResponseToken = new RegResponseToken();

                using (GetToken getToken = new GetToken())
                {
                    regResponseToken = getToken.TokenNow();
                }

                return regResponseToken;
            }
        }

        public class RegResponseWO
        {
            public List<Item> Items { get; set; }
            public string PartNumber { get; set; }
            public string WorkOrder { get; set; }
        }
        public class Item
        {
            public List<string> MacAddress { get; set; }
            public string SerialNumber { get; set; }
        }

        private void txtWO_Number_Filha1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtWO_Number_Filha1.Text.Length == 14)
                {
                    if (string.IsNullOrEmpty(txtWO_Number_Filha1.Text))
                    {
                        MessageBox.Show("Não existe WorkOrder !!!!");
                        return;
                    }
                    if (txtWO_Number_Filha1.Text.Length < 14)
                    {
                        MessageBox.Show("Tem que ter 14 caracteres !!!!");
                        return;
                    }

                    if (txtPlaca2.Text == "US")
                    {
                        CarregaFilhaUS(txtWO_Number_Filha1.Text);
                        txtWO_Number_Filha2.Text = "";
                        txtWO_Number_Filha2.Focus();
                    }
                    else if (txtPlaca2.Text == "IO")
                    {
                        CarregaFilhaIO(txtWO_Number_Filha1.Text);
                        btnMudarFile(true);
                        btnCarregarTXT.Focus();
                    }
                }
                else
                {
                    MessageBox.Show("Tem que ter 14 caracteres !!!!");
                    txtWO_Number_Filha1.Text = "";
                    txtWO_Number_Filha1.Focus();
                }
            }
        }


        private void CarregaFoto()
        {
            string PNimagem = Path.Combine(caminhoFotos, PNMae_MB + ".jpg");
            string PNimagemDefault = Path.Combine(caminhoFotos, "Asus.jpg");

            if (Directory.Exists(caminhoFotos))
            {
                if (File.Exists(PNimagem))
                {
                    pictureBox1.Image = Image.FromFile(PNimagem);
                }
                else
                {
                    pictureBox1.Image = Image.FromFile(PNimagemDefault);
                }
            }
        }
        private void txtPN_Mae_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (string.IsNullOrEmpty(txtPN_Mae.Text))
                {
                    txtPN_Mae.Text = "";
                    txtPN_Mae.Focus();
                    return;
                }

                if (txtPN_Mae.Text.Length >= 8)
                {
                    if (PNMae_MB.Contains(txtPN_Mae.Text.Trim()))
                    {
                        if (groupBox2.Visible)
                        {
                            groupBox2.Enabled = true;
                            txtWO_Number_Filha1.Text = "";
                            txtWO_Number_Filha1.Focus();
                        }
                        else
                        {
                            btnMudarFile(true);
                            btnCarregarTXT.Focus();
                        }
                    }
                    else
                    {
                        MessageBox.Show("PN Mãe não corresponde com o PN da WorkOrder");
                        txtPN_Mae.Text = "";
                        txtPN_Mae.Focus();
                    }
                }
                else
                {
                    MessageBox.Show("Tem que ter 14 caracteres !!!!");
                    txtPN_Mae.Text = "";
                    txtPN_Mae.Focus();
                }
            }
        }

        private void btnMudarFile(bool someParameter)
        {
            if (someParameter)
            {
                btnSair.Visible = someParameter;
                btnCarregarTXT.BackColor = Color.GreenYellow;
                btnCarregarTXT.ForeColor = Color.Blue;
                btnCarregarTXT.Enabled = someParameter;
                btnCarregarTXT.Focus();
            }
            else
            {
                btnSair.Visible = someParameter;
                btnCarregarTXT.BackColor = Color.DarkRed;
                btnCarregarTXT.ForeColor = Color.White;
                btnCarregarTXT.Enabled = someParameter;
            }
        }


        private void btnCancelar()
        {
            groupBox2.Visible = false;
            groupBox3.Visible = false;
            txtWO_Number_Mae.Text = "";
            txtQtd_Mae.Text = "0";
            txtQtd_Mae_laser.Text = "0";
            txtSKU_Mae.Text = "";
            txtPN_Mae.Text = "";

            txtWO_Number_Filha1.Text = "";
            txtQtd_Filha1.Text = "0";

            txtWO_Number_Filha2.Text = "";
            txtQtd_Filha2.Text = "0";

            txtWO_Number_Mae.Enabled = true;
            txtWO_Number_Filha1.Enabled = true;
            txtWO_Number_Filha2.Enabled = true;

            txtWO_Number_Mae.Focus();
        }


        private void txtWO_Number_Filha2_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtWO_Number_Filha2.Text.Length == 14)
                {
                    if (string.IsNullOrEmpty(txtWO_Number_Filha2.Text))
                    {
                        MessageBox.Show("Não existe WorkOrder !!!!");
                        return;
                    }
                    if (txtWO_Number_Filha2.Text.Length < 14)
                    {
                        MessageBox.Show("Tem que ter 14 caracteres !!!!");
                        return;
                    }

                    if (txtPlaca3.Text == "LD")
                    {
                        CarregaFilhaLD(txtWO_Number_Filha2.Text);
                        btnMudarFile(true);
                        txtQtdLote.Focus();
                    }
                }
                else
                {
                    MessageBox.Show("Tem que ter 14 caracteres !!!!");
                    txtWO_Number_Filha1.Text = "";
                    txtWO_Number_Filha1.Focus();
                }
            }
        }

        private void txtQtdLote_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtQtdLote.Text, out int qtd))
            {
                if (qtd > 50)
                {
                    txtQtdLote.Text = "50";
                    MessageBox.Show("A quantidade máxima do lote é 50 unidades.");
                }
            }
        }

        private void txtQtdLote_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void txtQtdLote_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtQtdLote.Text == "0" || string.IsNullOrEmpty(txtQtdLote.Text))
                {
                    MessageBox.Show("Quantidade do lote deve ser maior que zero.");
                    txtQtdLote.Text = "";
                    txtQtdLote.Focus();
                    return;
                }
                btnCarregarTXT.Focus();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblDataHora.Text = "V1.2 -> " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

            string dataAtual = DateTime.Now.ToString("yyyyMMdd");

            if (_dataWatcher != dataAtual)
            {
                _dataWatcher = dataAtual;

                Log($"Mudança de data detectada. Reiniciando Watcher para {_dataWatcher}");

                IniciarWatcher();
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (File.Exists(CaminhoLaiser))
            {
                string conteudo = File.ReadAllText(CaminhoLaiser);

                if (string.IsNullOrEmpty(conteudo) || conteudo.All(char.IsWhiteSpace))
                {
                    var parametros = listaIDP.ToList();

                    string sqlupdate = $@"UPDATE product SET status_code = '2' WHERE idProduct IN ({string.Join(",", parametros)})";
                    try
                    {
                        ConexaoDB.CRUD_tabela(sqlupdate);
                    }
                    catch (MySqlException erre)
                    {
                        MessageBox.Show($@"Erro ao atualiza DB");
                        txtListaScanner.Text = erre.ToString();
                    }

                    txtListaScanner.Text += $@"******************************************" + Environment.NewLine;
                    txtListaScanner.Text += $@"Pronto para carregar a Laiser " + Environment.NewLine;
                    txtListaScanner.SelectionStart = txtListaScanner.Text.Length;
                    txtListaScanner.ScrollToCaret();

                    timer3.Enabled = false;
                    lblAguardeLaiser.Visible = false;
                    pictureBox2.Visible = false;
                    btnMudarFile(true);
                    timer2.Enabled = false;

                }
                else
                {
                    string[] lconteudo = File.ReadAllLines(CaminhoLaiser);
                    txtListaScanner.Text += $@"O arquivo da Leiser tem conteúdo!!!!" + Environment.NewLine;
                    txtListaScanner.Text += lconteudo[0] + Environment.NewLine;
                    txtListaScanner.SelectionStart = txtListaScanner.Text.Length;
                    txtListaScanner.ScrollToCaret();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (ImagemTexto)
            {
                pictureBox1.BringToFront();
                ImagemTexto = false;
            }
            else
            {
                pictureBox1.SendToBack();
                ImagemTexto = true;
            }
        }

        private void textBox8_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                txtListaScanner.Text += textBox8.Text + Environment.NewLine;
                txtListaScanner.SelectionStart = txtListaScanner.Text.Length;
                txtListaScanner.ScrollToCaret();
                textBox8.Text = "";
                textBox8.Focus();
            }
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            if (lblAguardeLaiser.Visible)
            {
                lblAguardeLaiser.Visible = false;
            }
            else
            {
                lblAguardeLaiser.Visible = true;
            }

            pictureBox2.Left = posicao + (int)DateTime.Now.Second;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            string nomeLog = $@"c:\Teste\log_{DateTime.Now.ToString("yyyyMMdd_HHmmss")}.txt";
            File.AppendAllLines(nomeLog, txtListaScanner.Lines);
            this.Close();
        }

        private void btnMinimizarTela_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void txtListaScanner_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPN_Mae_TextChanged(object sender, EventArgs e)
        {

        }

        private void Log(string mensagem)
        {
            try
            {
                string pasta = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Logs");

                Directory.CreateDirectory(pasta);

                string logPath = Path.Combine(
                    pasta,
                    "service_log.txt");

                lock (_logLock)
                {
                    File.AppendAllText(
                        logPath,
                        $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {mensagem}{Environment.NewLine}");
                }
            }
            catch
            {
                // Nunca derrubar o serviço por falha de log
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (Form2 frm = new Form2())
            {
                frm.WorkOrder = txtWO_Number_Mae.Text;  
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show(
                        "Executar UPDATE");
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AtualisaDB();
        }
    }
}