using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace WorkOrderL06
{
    public partial class Form2 : Form
    {
        public Label lblStatus0;
        public Label lblStatus1;
        public Label lblStatus2;

        public DataGridView dgvResumo;
        public DataGridView dgvStatus0;

        public Button btnOk;
        public Button btnCancelar;

        public string WorkOrder { get; set; }


        public Form2()
        {
            InitializeComponentCustom();
            this.Load += Form2_Load;
            
        }

        private void InitializeComponentCustom()
        {
            SuspendLayout();

            Text = "Resumo SerialOut";
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            BackColor = Color.White;
            MinimumSize = new Size(1100, 800);

            //----------------------------------------
            // TÍTULO
            //----------------------------------------

            Label lblTitulo = new Label();
            lblTitulo.Text = "RESUMO DO ARQUIVO SERIALOUT.TXT";
            lblTitulo.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 15);

            //----------------------------------------
            // STATUS 0
            //----------------------------------------

            Panel pnlStatus0 = new Panel();
            pnlStatus0.BackColor = Color.LightGreen;
            pnlStatus0.Location = new Point(20, 70);
            pnlStatus0.Size = new Size(250, 90);

            Label lblTitulo0 = new Label();
            lblTitulo0.Text = "STATUS 0";
            lblTitulo0.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTitulo0.Location = new Point(10, 10);
            lblTitulo0.AutoSize = true;

            Label lblTexto0 = new Label();
            lblTexto0.Text = "Pronto para imprimir";
            lblTexto0.Location = new Point(10, 35);
            lblTexto0.AutoSize = true;

            lblStatus0 = new Label();
            lblStatus0.Text = "0";
            lblStatus0.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblStatus0.Location = new Point(180, 20);
            lblStatus0.AutoSize = true;

            pnlStatus0.Controls.Add(lblTitulo0);
            pnlStatus0.Controls.Add(lblTexto0);
            pnlStatus0.Controls.Add(lblStatus0);

            //----------------------------------------
            // STATUS 1
            //----------------------------------------

            Panel pnlStatus1 = new Panel();
            pnlStatus1.BackColor = Color.Khaki;
            pnlStatus1.Location = new Point(290, 70);
            pnlStatus1.Size = new Size(250, 90);

            Label lblTitulo1 = new Label();
            lblTitulo1.Text = "STATUS 1";
            lblTitulo1.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTitulo1.Location = new Point(10, 10);
            lblTitulo1.AutoSize = true;

            Label lblTexto1 = new Label();
            lblTexto1.Text = "Em processo Laser";
            lblTexto1.Location = new Point(10, 35);
            lblTexto1.AutoSize = true;

            lblStatus1 = new Label();
            lblStatus1.Text = "0";
            lblStatus1.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblStatus1.Location = new Point(180, 20);
            lblStatus1.AutoSize = true;

            pnlStatus1.Controls.Add(lblTitulo1);
            pnlStatus1.Controls.Add(lblTexto1);
            pnlStatus1.Controls.Add(lblStatus1);

            //----------------------------------------
            // STATUS 2
            //----------------------------------------

            Panel pnlStatus2 = new Panel();
            pnlStatus2.BackColor = Color.LightSkyBlue;
            pnlStatus2.Location = new Point(560, 70);
            pnlStatus2.Size = new Size(250, 90);

            Label lblTitulo2 = new Label();
            lblTitulo2.Text = "STATUS 2";
            lblTitulo2.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTitulo2.Location = new Point(10, 10);
            lblTitulo2.AutoSize = true;

            Label lblTexto2 = new Label();
            lblTexto2.Text = "Impressão finalizada";
            lblTexto2.Location = new Point(10, 35);
            lblTexto2.AutoSize = true;

            lblStatus2 = new Label();
            lblStatus2.Text = "0";
            lblStatus2.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblStatus2.Location = new Point(180, 20);
            lblStatus2.AutoSize = true;

            pnlStatus2.Controls.Add(lblTitulo2);
            pnlStatus2.Controls.Add(lblTexto2);
            pnlStatus2.Controls.Add(lblStatus2);

            //----------------------------------------
            // RESUMO WO
            //----------------------------------------

            Label lblResumo = new Label();
            lblResumo.Text = "RESUMO POR WORKORDER";
            lblResumo.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblResumo.AutoSize = true;
            lblResumo.Location = new Point(20, 180);

            dgvResumo = new DataGridView();

            dgvResumo.Location = new Point(20, 210);
            dgvResumo.Size = new Size(1150, 250);

            dgvResumo.ReadOnly = true;
            dgvResumo.MultiSelect = false;
            dgvResumo.RowHeadersVisible = false;

            dgvResumo.AllowUserToAddRows = false;
            dgvResumo.AllowUserToDeleteRows = false;

            dgvResumo.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvResumo.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvResumo.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right;

            dgvResumo.EnableHeadersVisualStyles = false;

            dgvResumo.ColumnHeadersDefaultCellStyle.BackColor =
                Color.Navy;

            dgvResumo.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvResumo.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            //----------------------------------------
            // SERIAL STATUS 0
            //----------------------------------------

            Label lblSerial = new Label();
            lblSerial.Text = "SERIAIS COM STATUS 0";
            lblSerial.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblSerial.AutoSize = true;
            lblSerial.Location = new Point(20, 480);

            dgvStatus0 = new DataGridView();

            dgvStatus0.Location = new Point(20, 510);
            dgvStatus0.Size = new Size(1150, 180);

            dgvStatus0.ReadOnly = true;
            dgvStatus0.RowHeadersVisible = false;

            dgvStatus0.AllowUserToAddRows = false;
            dgvStatus0.AllowUserToDeleteRows = false;

            dgvStatus0.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvStatus0.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvStatus0.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            dgvStatus0.EnableHeadersVisualStyles = false;

            dgvStatus0.ColumnHeadersDefaultCellStyle.BackColor =
                Color.ForestGreen;

            dgvStatus0.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvStatus0.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            //----------------------------------------
            // BOTÃO OK
            //----------------------------------------
           Panel pnlBotoes = new Panel();

            pnlBotoes.Dock = DockStyle.Bottom;
            pnlBotoes.Height = 80;

            btnOk = new Button();

            btnOk.Name = "btnOk";
            btnOk.Text = "CONFIRMAR UPDATE";

            btnOk.BackColor = Color.SeaGreen;
            btnOk.ForeColor = Color.White;

            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.FlatAppearance.BorderSize = 0;

            btnOk.Font = new Font(
                "Segoe UI",
                11,
                FontStyle.Bold);

            btnOk.Size = new Size(220, 55);

            btnOk.Location = new Point(1000, 10);

            btnOk.Click += BtnOk_Click;


            btnCancelar = new Button();

            btnCancelar.Text = "CANCELAR";

            btnCancelar.BackColor = Color.Firebrick;
            btnCancelar.ForeColor = Color.White;

            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderSize = 0;

            btnCancelar.Font = new Font(
                "Segoe UI",
                11,
                FontStyle.Bold);

            btnCancelar.Size = new Size(180, 55);

            btnCancelar.Location = new Point(1260, 10);

            btnCancelar.Click += BtnCancelar_Click;

            pnlBotoes.Controls.Add(btnOk);
            pnlBotoes.Controls.Add(btnCancelar);

            Controls.Add(pnlBotoes);
            //----------------------------------------
            // ADICIONA CONTROLES
            //----------------------------------------

            Controls.Add(lblTitulo);

            Controls.Add(pnlStatus0);
            Controls.Add(pnlStatus1);
            Controls.Add(pnlStatus2);

            Controls.Add(lblResumo);
            Controls.Add(dgvResumo);

            Controls.Add(lblSerial);
            Controls.Add(dgvStatus0);

            Controls.Add(btnOk);
            Controls.Add(btnCancelar);

            ResumeLayout(false);
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            try
            {
                CarregarDados();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CarregarDados()
        {
            

            List<SerialInfo> dados =
                ConsultarBanco(WorkOrder);

            lblStatus0.Text =
                dados.Count(x => x.StatusCode == 0)
                     .ToString();

            lblStatus1.Text =
                dados.Count(x => x.StatusCode == 1)
                     .ToString();

            lblStatus2.Text =
                dados.Count(x => x.StatusCode == 2)
                     .ToString();

            dgvResumo.DataSource =
                dados
                .GroupBy(x => x.WorkOrder)
                .Select(x => new
                {
                    WorkOrder = x.Key,

                    Status0 =
                        x.Count(y =>
                            y.StatusCode == 0),

                    Status1 =
                        x.Count(y =>
                            y.StatusCode == 1),

                    Status2 =
                        x.Count(y =>
                            y.StatusCode == 2),

                    Total = x.Count()
                })
                .OrderBy(x => x.WorkOrder)
                .ToList();

            dgvStatus0.DataSource =
                dados
                .OrderBy(x => x.WorkOrder)
                .ThenBy(x => x.SerialNumber)
                .Select(x => new
                {
                    x.WorkOrder,
                    Serial = x.SerialNumber,
                    Status = x.StatusCode
                })
                .ToList();
        }

        private List<SerialInfo> ConsultarBanco( string _Workorder)
        {
            List<SerialInfo> lista =
                new List<SerialInfo>();

            if (string.IsNullOrWhiteSpace(_Workorder))
                return lista;

            string sql = $@"SELECT WorkOrder,Serial_Number,Status_Code
                            FROM product
                            WHERE WorkOrder ='{_Workorder}'";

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
            string arquivo = Path.Combine(
                @"C:\JIO LASER SOFTWARE\debug\SaveFile",
                DateTime.Now.ToString("yyyyMMdd"),
                "SerialOut.txt");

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
    }
}