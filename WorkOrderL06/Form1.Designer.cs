using System.Drawing;
using System.Windows.Forms;

namespace WorkOrderL06
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnCarregarTXT = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtQtd_Mae_texto = new System.Windows.Forms.TextBox();
            this.txtPlaca1 = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.txtInformacaoMae = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtPN_Mae = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtQtd_Mae_laser = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtQtd_Mae = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtSKU_Mae = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtWO_Number_Mae = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtPlaca2 = new System.Windows.Forms.TextBox();
            this.txtQtd_Filha1 = new System.Windows.Forms.TextBox();
            this.txtWO_Number_Filha1 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtPlaca3 = new System.Windows.Forms.TextBox();
            this.txtQtd_Filha2 = new System.Windows.Forms.TextBox();
            this.txtWO_Number_Filha2 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtListaScanner = new System.Windows.Forms.TextBox();
            this.textBox8 = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtQtdLote = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.lblDataHora = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblAguardeLaiser = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.button1 = new System.Windows.Forms.Button();
            this.timer3 = new System.Windows.Forms.Timer(this.components);
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btnSair = new System.Windows.Forms.Button();
            this.btnMinimizarTela = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCarregarTXT
            // 
            this.btnCarregarTXT.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnCarregarTXT.Enabled = false;
            this.btnCarregarTXT.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCarregarTXT.ForeColor = System.Drawing.Color.Yellow;
            this.btnCarregarTXT.Location = new System.Drawing.Point(579, 27);
            this.btnCarregarTXT.Name = "btnCarregarTXT";
            this.btnCarregarTXT.Size = new System.Drawing.Size(154, 59);
            this.btnCarregarTXT.TabIndex = 8;
            this.btnCarregarTXT.Text = "Criar TXT para Laser";
            this.btnCarregarTXT.UseVisualStyleBackColor = false;
            this.btnCarregarTXT.Click += new System.EventHandler(this.btnCarregarTXT_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txtQtd_Mae_texto);
            this.groupBox1.Controls.Add(this.txtPlaca1);
            this.groupBox1.Controls.Add(this.label17);
            this.groupBox1.Controls.Add(this.txtInformacaoMae);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.txtPN_Mae);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.txtQtd_Mae_laser);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtQtd_Mae);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtSKU_Mae);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtWO_Number_Mae);
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Underline | System.Drawing.FontStyle.Strikeout))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.Lime;
            this.groupBox1.Location = new System.Drawing.Point(12, 16);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(514, 319);
            this.groupBox1.TabIndex = 21;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.SystemColors.ControlText;
            this.label8.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label8.Location = new System.Drawing.Point(374, 81);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(52, 19);
            this.label8.TabIndex = 32;
            this.label8.Text = "Texto:";
            // 
            // txtQtd_Mae_texto
            // 
            this.txtQtd_Mae_texto.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQtd_Mae_texto.ForeColor = System.Drawing.Color.Blue;
            this.txtQtd_Mae_texto.Location = new System.Drawing.Point(432, 76);
            this.txtQtd_Mae_texto.Name = "txtQtd_Mae_texto";
            this.txtQtd_Mae_texto.Size = new System.Drawing.Size(60, 29);
            this.txtQtd_Mae_texto.TabIndex = 31;
            this.txtQtd_Mae_texto.Text = "0";
            this.txtQtd_Mae_texto.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtPlaca1
            // 
            this.txtPlaca1.BackColor = System.Drawing.SystemColors.InfoText;
            this.txtPlaca1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPlaca1.ForeColor = System.Drawing.Color.Yellow;
            this.txtPlaca1.Location = new System.Drawing.Point(387, 28);
            this.txtPlaca1.Name = "txtPlaca1";
            this.txtPlaca1.Size = new System.Drawing.Size(105, 29);
            this.txtPlaca1.TabIndex = 30;
            this.txtPlaca1.Text = "MB";
            this.txtPlaca1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.BackColor = System.Drawing.SystemColors.ControlText;
            this.label17.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label17.Location = new System.Drawing.Point(216, 222);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(85, 19);
            this.label17.TabIndex = 29;
            this.label17.Text = "Informação";
            // 
            // txtInformacaoMae
            // 
            this.txtInformacaoMae.BackColor = System.Drawing.SystemColors.InfoText;
            this.txtInformacaoMae.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInformacaoMae.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.txtInformacaoMae.Location = new System.Drawing.Point(6, 244);
            this.txtInformacaoMae.Name = "txtInformacaoMae";
            this.txtInformacaoMae.Size = new System.Drawing.Size(502, 22);
            this.txtInformacaoMae.TabIndex = 27;
            this.txtInformacaoMae.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.SystemColors.ControlText;
            this.label16.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label16.Location = new System.Drawing.Point(6, 180);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(145, 19);
            this.label16.TabIndex = 26;
            this.label16.Text = "Part Number Painel:";
            // 
            // txtPN_Mae
            // 
            this.txtPN_Mae.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPN_Mae.ForeColor = System.Drawing.Color.Red;
            this.txtPN_Mae.Location = new System.Drawing.Point(152, 173);
            this.txtPN_Mae.Name = "txtPN_Mae";
            this.txtPN_Mae.Size = new System.Drawing.Size(275, 29);
            this.txtPN_Mae.TabIndex = 25;
            this.txtPN_Mae.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPN_Mae.TextChanged += new System.EventHandler(this.txtPN_Mae_TextChanged);
            this.txtPN_Mae.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtPN_Mae_KeyUp);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.SystemColors.ControlText;
            this.label12.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label12.Location = new System.Drawing.Point(223, 82);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(61, 19);
            this.label12.TabIndex = 16;
            this.label12.Text = "Layser:";
            // 
            // txtQtd_Mae_laser
            // 
            this.txtQtd_Mae_laser.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQtd_Mae_laser.ForeColor = System.Drawing.Color.Blue;
            this.txtQtd_Mae_laser.Location = new System.Drawing.Point(290, 76);
            this.txtQtd_Mae_laser.Name = "txtQtd_Mae_laser";
            this.txtQtd_Mae_laser.Size = new System.Drawing.Size(60, 29);
            this.txtQtd_Mae_laser.TabIndex = 15;
            this.txtQtd_Mae_laser.Text = "0";
            this.txtQtd_Mae_laser.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.ControlText;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label3.Location = new System.Drawing.Point(7, 82);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 19);
            this.label3.TabIndex = 13;
            this.label3.Text = "Quantidade:";
            // 
            // txtQtd_Mae
            // 
            this.txtQtd_Mae.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQtd_Mae.ForeColor = System.Drawing.Color.Blue;
            this.txtQtd_Mae.Location = new System.Drawing.Point(100, 76);
            this.txtQtd_Mae.Name = "txtQtd_Mae";
            this.txtQtd_Mae.Size = new System.Drawing.Size(100, 29);
            this.txtQtd_Mae.TabIndex = 12;
            this.txtQtd_Mae.Text = "0";
            this.txtQtd_Mae.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.ControlText;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(19, 130);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 19);
            this.label2.TabIndex = 11;
            this.label2.Text = "SKU - Placa Mãe:";
            // 
            // txtSKU_Mae
            // 
            this.txtSKU_Mae.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSKU_Mae.ForeColor = System.Drawing.Color.Red;
            this.txtSKU_Mae.Location = new System.Drawing.Point(152, 124);
            this.txtSKU_Mae.Name = "txtSKU_Mae";
            this.txtSKU_Mae.Size = new System.Drawing.Size(275, 29);
            this.txtSKU_Mae.TabIndex = 10;
            this.txtSKU_Mae.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtSKU_Mae.TextChanged += new System.EventHandler(this.txtModelo_PN_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ControlText;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(27, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(123, 19);
            this.label1.TabIndex = 9;
            this.label1.Text = "Workorder Mãe:";
            // 
            // txtWO_Number_Mae
            // 
            this.txtWO_Number_Mae.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWO_Number_Mae.ForeColor = System.Drawing.Color.Blue;
            this.txtWO_Number_Mae.Location = new System.Drawing.Point(152, 28);
            this.txtWO_Number_Mae.Name = "txtWO_Number_Mae";
            this.txtWO_Number_Mae.Size = new System.Drawing.Size(190, 29);
            this.txtWO_Number_Mae.TabIndex = 8;
            this.txtWO_Number_Mae.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtWO_Number_Mae.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtWO_Number_Mae_KeyUp);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtPlaca2);
            this.groupBox2.Controls.Add(this.txtQtd_Filha1);
            this.groupBox2.Controls.Add(this.txtWO_Number_Filha1);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Enabled = false;
            this.groupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Underline | System.Drawing.FontStyle.Strikeout))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.groupBox2.Location = new System.Drawing.Point(12, 341);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(514, 129);
            this.groupBox2.TabIndex = 22;
            this.groupBox2.TabStop = false;
            this.groupBox2.Visible = false;
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // txtPlaca2
            // 
            this.txtPlaca2.BackColor = System.Drawing.SystemColors.InfoText;
            this.txtPlaca2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPlaca2.ForeColor = System.Drawing.Color.Yellow;
            this.txtPlaca2.Location = new System.Drawing.Point(387, 32);
            this.txtPlaca2.Name = "txtPlaca2";
            this.txtPlaca2.Size = new System.Drawing.Size(105, 29);
            this.txtPlaca2.TabIndex = 31;
            this.txtPlaca2.Text = "US";
            this.txtPlaca2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtQtd_Filha1
            // 
            this.txtQtd_Filha1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQtd_Filha1.ForeColor = System.Drawing.Color.Blue;
            this.txtQtd_Filha1.Location = new System.Drawing.Point(152, 85);
            this.txtQtd_Filha1.Name = "txtQtd_Filha1";
            this.txtQtd_Filha1.Size = new System.Drawing.Size(100, 29);
            this.txtQtd_Filha1.TabIndex = 22;
            this.txtQtd_Filha1.Text = "0";
            this.txtQtd_Filha1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtWO_Number_Filha1
            // 
            this.txtWO_Number_Filha1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWO_Number_Filha1.ForeColor = System.Drawing.Color.Blue;
            this.txtWO_Number_Filha1.Location = new System.Drawing.Point(152, 35);
            this.txtWO_Number_Filha1.Name = "txtWO_Number_Filha1";
            this.txtWO_Number_Filha1.Size = new System.Drawing.Size(190, 29);
            this.txtWO_Number_Filha1.TabIndex = 21;
            this.txtWO_Number_Filha1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtWO_Number_Filha1.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtWO_Number_Filha1_KeyUp);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.SystemColors.ControlText;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label5.Location = new System.Drawing.Point(59, 92);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(91, 19);
            this.label5.TabIndex = 20;
            this.label5.Text = "Quantidade:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.ControlText;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label4.Location = new System.Drawing.Point(22, 42);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(128, 19);
            this.label4.TabIndex = 19;
            this.label4.Text = "WorkOrder Filha:";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtPlaca3);
            this.groupBox3.Controls.Add(this.txtQtd_Filha2);
            this.groupBox3.Controls.Add(this.txtWO_Number_Filha2);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Enabled = false;
            this.groupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Underline | System.Drawing.FontStyle.Strikeout))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.groupBox3.Location = new System.Drawing.Point(12, 486);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(514, 129);
            this.groupBox3.TabIndex = 23;
            this.groupBox3.TabStop = false;
            this.groupBox3.Visible = false;
            this.groupBox3.Enter += new System.EventHandler(this.groupBox3_Enter);
            // 
            // txtPlaca3
            // 
            this.txtPlaca3.BackColor = System.Drawing.SystemColors.InfoText;
            this.txtPlaca3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPlaca3.ForeColor = System.Drawing.Color.Yellow;
            this.txtPlaca3.Location = new System.Drawing.Point(387, 30);
            this.txtPlaca3.Name = "txtPlaca3";
            this.txtPlaca3.Size = new System.Drawing.Size(105, 29);
            this.txtPlaca3.TabIndex = 32;
            this.txtPlaca3.Text = "DL";
            this.txtPlaca3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtQtd_Filha2
            // 
            this.txtQtd_Filha2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQtd_Filha2.ForeColor = System.Drawing.Color.Blue;
            this.txtQtd_Filha2.Location = new System.Drawing.Point(152, 78);
            this.txtQtd_Filha2.Name = "txtQtd_Filha2";
            this.txtQtd_Filha2.Size = new System.Drawing.Size(100, 29);
            this.txtQtd_Filha2.TabIndex = 24;
            this.txtQtd_Filha2.Text = "0";
            this.txtQtd_Filha2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtWO_Number_Filha2
            // 
            this.txtWO_Number_Filha2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWO_Number_Filha2.ForeColor = System.Drawing.Color.Blue;
            this.txtWO_Number_Filha2.Location = new System.Drawing.Point(152, 30);
            this.txtWO_Number_Filha2.Name = "txtWO_Number_Filha2";
            this.txtWO_Number_Filha2.Size = new System.Drawing.Size(190, 29);
            this.txtWO_Number_Filha2.TabIndex = 23;
            this.txtWO_Number_Filha2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtWO_Number_Filha2.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtWO_Number_Filha2_KeyUp);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.SystemColors.ControlText;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label6.Location = new System.Drawing.Point(59, 85);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(91, 19);
            this.label6.TabIndex = 22;
            this.label6.Text = "Quantidade:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.SystemColors.ControlText;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label7.Location = new System.Drawing.Point(22, 37);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(128, 19);
            this.label7.TabIndex = 21;
            this.label7.Text = "WorkOrder Filha:";
            // 
            // txtListaScanner
            // 
            this.txtListaScanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.txtListaScanner.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtListaScanner.ForeColor = System.Drawing.Color.Yellow;
            this.txtListaScanner.Location = new System.Drawing.Point(554, 214);
            this.txtListaScanner.Multiline = true;
            this.txtListaScanner.Name = "txtListaScanner";
            this.txtListaScanner.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtListaScanner.Size = new System.Drawing.Size(870, 512);
            this.txtListaScanner.TabIndex = 24;
            this.txtListaScanner.TextChanged += new System.EventHandler(this.txtListaScanner_TextChanged);
            // 
            // textBox8
            // 
            this.textBox8.Font = new System.Drawing.Font("Roboto Condensed", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox8.Location = new System.Drawing.Point(554, 143);
            this.textBox8.Name = "textBox8";
            this.textBox8.Size = new System.Drawing.Size(870, 30);
            this.textBox8.TabIndex = 25;
            this.textBox8.KeyUp += new System.Windows.Forms.KeyEventHandler(this.textBox8_KeyUp);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.SystemColors.ControlText;
            this.label10.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label10.Location = new System.Drawing.Point(848, 119);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(135, 19);
            this.label10.TabIndex = 26;
            this.label10.Text = "Scaner o QRCode:";
            // 
            // txtQtdLote
            // 
            this.txtQtdLote.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQtdLote.Location = new System.Drawing.Point(852, 38);
            this.txtQtdLote.Name = "txtQtdLote";
            this.txtQtdLote.Size = new System.Drawing.Size(100, 35);
            this.txtQtdLote.TabIndex = 27;
            this.txtQtdLote.Text = "50";
            this.txtQtdLote.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtQtdLote.TextChanged += new System.EventHandler(this.txtQtdLote_TextChanged);
            this.txtQtdLote.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtQtdLote_KeyPress);
            this.txtQtdLote.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtQtdLote_KeyUp);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.SystemColors.ControlText;
            this.label11.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label11.Location = new System.Drawing.Point(864, 16);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(88, 19);
            this.label11.TabIndex = 28;
            this.label11.Text = "Qtd lote 50:";
            // 
            // lblDataHora
            // 
            this.lblDataHora.AutoSize = true;
            this.lblDataHora.ForeColor = System.Drawing.Color.Lime;
            this.lblDataHora.Location = new System.Drawing.Point(9, 788);
            this.lblDataHora.Name = "lblDataHora";
            this.lblDataHora.Size = new System.Drawing.Size(65, 13);
            this.lblDataHora.TabIndex = 29;
            this.lblDataHora.Text = "Data e Hora";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Black;
            this.pictureBox1.Location = new System.Drawing.Point(798, 214);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(385, 512);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 30;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // lblAguardeLaiser
            // 
            this.lblAguardeLaiser.AutoSize = true;
            this.lblAguardeLaiser.BackColor = System.Drawing.SystemColors.ControlText;
            this.lblAguardeLaiser.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAguardeLaiser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblAguardeLaiser.Location = new System.Drawing.Point(958, 47);
            this.lblAguardeLaiser.Name = "lblAguardeLaiser";
            this.lblAguardeLaiser.Size = new System.Drawing.Size(244, 19);
            this.lblAguardeLaiser.TabIndex = 31;
            this.lblAguardeLaiser.Text = "Aguarde toda impressao das PCBs.";
            this.lblAguardeLaiser.Visible = false;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // timer2
            // 
            this.timer2.Interval = 45000;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(418, 621);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(108, 56);
            this.button1.TabIndex = 32;
            this.button1.Text = "Muda Foto ou Texto";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // timer3
            // 
            this.timer3.Interval = 300;
            this.timer3.Tick += new System.EventHandler(this.timer3_Tick);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(1200, 12);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(124, 118);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 33;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Visible = false;
            // 
            // btnSair
            // 
            this.btnSair.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnSair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSair.ForeColor = System.Drawing.Color.Black;
            this.btnSair.Image = ((System.Drawing.Image)(resources.GetObject("btnSair.Image")));
            this.btnSair.Location = new System.Drawing.Point(12, 666);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(169, 71);
            this.btnSair.TabIndex = 34;
            this.btnSair.UseVisualStyleBackColor = true;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // btnMinimizarTela
            // 
            this.btnMinimizarTela.Location = new System.Drawing.Point(23, 621);
            this.btnMinimizarTela.Name = "btnMinimizarTela";
            this.btnMinimizarTela.Size = new System.Drawing.Size(151, 39);
            this.btnMinimizarTela.TabIndex = 35;
            this.btnMinimizarTela.Text = "Minimizar Tela";
            this.btnMinimizarTela.UseVisualStyleBackColor = true;
            this.btnMinimizarTela.Click += new System.EventHandler(this.btnMinimizarTela_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.DodgerBlue;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(423, 683);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(103, 57);
            this.button2.TabIndex = 36;
            this.button2.Text = "CONSULTA";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(302, 629);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 37;
            this.button3.Text = "button3";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Visible = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlText;
            this.ClientSize = new System.Drawing.Size(1436, 821);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.txtListaScanner);
            this.Controls.Add(this.btnMinimizarTela);
            this.Controls.Add(this.btnSair);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblAguardeLaiser);
            this.Controls.Add(this.lblDataHora);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtQtdLote);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.textBox8);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnCarregarTXT);
            this.Controls.Add(this.pictureBox1);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Workorder Laser V1.0";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnCarregarTXT;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtQtd_Mae;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSKU_Mae;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtWO_Number_Mae;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtQtd_Filha1;
        private System.Windows.Forms.TextBox txtWO_Number_Filha1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtQtd_Filha2;
        private System.Windows.Forms.TextBox txtWO_Number_Filha2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtListaScanner;
        private System.Windows.Forms.TextBox textBox8;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtQtdLote;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtQtd_Mae_laser;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblDataHora;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtPN_Mae;
        private System.Windows.Forms.TextBox txtInformacaoMae;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtPlaca1;
        private System.Windows.Forms.TextBox txtPlaca3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblAguardeLaiser;
        private System.Windows.Forms.TextBox txtPlaca2;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Timer timer3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtQtd_Mae_texto;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.Button btnMinimizarTela;
        private System.Windows.Forms.Button button2;
        private Button button3;
    }
}

