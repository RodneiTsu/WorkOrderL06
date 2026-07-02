using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkOrderL06
{
    internal class Product_SKU
    {
        public int ID { get; set; }
        public string Product { get; set; }
        public string SKU { get; set; }
        public string Customer { get; set; }
        public string UPH { get; set; }
        public string Display { get; set; }
        public string OSVersion { get; set; }
        public DateTime DtCreate { get; set; }
        public string StatusCode { get; set; }
        public int Qty_Product { get; set; }
        public string WO { get; set; }
        public string OrderNumber { get; set; }
        public string SerialNumber { get; set; }
        public string ListSSN { get; set; }
        public string CtrRun12 { get; set; }
        public string CtrRun48 { get; set; }
        public int NPA_QTD { get; set; }
        public string User { get; set; }
        public string Linux { get; set; }
        public string TempoProcessador { get; set; }
        public int QtdPCBLaser { get; set; }
        public int QtdFilhas { get; set; }
        public string PNMae_MB { get; set; }
        public string PNFilha_IO { get; set; }
        public string PNFilha_US { get; set; }
        public string PNFilha_LD { get; set; }
        public bool PNMae_MB_Painel { get; set; }
        public bool PNFilha_IO_Painel { get; set; }
        public bool PNFilha_US_Painel { get; set; }
        public bool PNFilha_LD_Painel { get; set; }


        public Product_SKU()
        { }

        public Product_SKU(string _sku)
        {
            string sql = $@"SELECT * FROM product_sku where SKU='{_sku}'";

            DataTable product_sku = ConexaoDB.Carrega_Tabela(sql);
            if (product_sku.Rows.Count > 0)
            {
                foreach (DataRow dr in product_sku.Rows)
                {
                    ID = Convert.ToInt32(dr["ID"]);
                    Product = dr["Product"].ToString();
                    SKU = dr["SKU"].ToString();
                    Customer = dr["Customer"].ToString();
                    UPH = dr["UPH"].ToString();
                    Display = dr["Display"].ToString();
                    OSVersion = dr["OSVersion"].ToString();
                    DtCreate = Convert.ToDateTime(dr["DtCreate"]);
                    StatusCode = dr["StatusCode"].ToString();
                    Qty_Product = Convert.ToInt32(dr["Qty_Product"]);
                    WO = dr["WO"].ToString();
                    OrderNumber = dr["OrderNumber"].ToString();
                    SerialNumber = dr["SerialNumber"].ToString();
                    ListSSN = dr["ListSSN"].ToString();
                    CtrRun12 = dr["CtrRun12"].ToString();
                    CtrRun48 = dr["CtrRun48"].ToString();
                    NPA_QTD = Convert.ToInt32(dr["NPA_QTD"]);
                    User = dr["User"].ToString();
                    Linux = dr["Linux"].ToString();
                    TempoProcessador = dr["TempoProcessador"].ToString();
                    QtdPCBLaser = Convert.ToInt32(dr["QtdPCBLaser"]);
                    QtdFilhas = Convert.ToInt32(dr["QtdFilhas"]);
                    PNMae_MB = dr["PNMae_MB"].ToString();
                    PNFilha_IO = dr["PNFilha_IO"].ToString();
                    PNFilha_US = dr["PNFilha_US"].ToString();
                    PNFilha_LD = dr["PNFilha_LD"].ToString();
                    PNMae_MB_Painel = Convert.ToBoolean(dr["PNMae_MB_Painel"]);
                    PNFilha_IO_Painel = Convert.ToBoolean(dr["PNFilha_IO_Painel"]);
                    PNFilha_US_Painel = Convert.ToBoolean(dr["PNFilha_US_Painel"]);
                    PNFilha_LD_Painel = Convert.ToBoolean(dr["PNFilha_LD_Painel"]);
                }
            }
            else
            {
                ID = 0;
            }
        }
    } 
}

