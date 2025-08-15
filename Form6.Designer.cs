namespace otobüs_bilet_otomasyonu_Simay_Gür_20232452014
{
    partial class Form6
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form6));
            this.dgvSeferler = new System.Windows.Forms.DataGridView();
            this.ıdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nerdenDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nereyeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gidistarihiDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fiyatDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.saatDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.otobusIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.seferlerBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.otomasyonDataSet = new otobüs_bilet_otomasyonu_Simay_Gür_20232452014.otomasyonDataSet();
            this.button1 = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn9 = new System.Windows.Forms.Button();
            this.btn10 = new System.Windows.Forms.Button();
            this.btn11 = new System.Windows.Forms.Button();
            this.btn12 = new System.Windows.Forms.Button();
            this.btn13 = new System.Windows.Forms.Button();
            this.btn14 = new System.Windows.Forms.Button();
            this.btn15 = new System.Windows.Forms.Button();
            this.btn16 = new System.Windows.Forms.Button();
            this.btn17 = new System.Windows.Forms.Button();
            this.btn18 = new System.Windows.Forms.Button();
            this.btn19 = new System.Windows.Forms.Button();
            this.btn20 = new System.Windows.Forms.Button();
            this.btn21 = new System.Windows.Forms.Button();
            this.btn22 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.pnlKoltuklar = new System.Windows.Forms.Panel();
            this.seferlerTableAdapter = new otobüs_bilet_otomasyonu_Simay_Gür_20232452014.otomasyonDataSetTableAdapters.SeferlerTableAdapter();
            this.radioKadin = new System.Windows.Forms.RadioButton();
            this.radioErkek = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSeferler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.seferlerBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.otomasyonDataSet)).BeginInit();
            this.pnlKoltuklar.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvSeferler
            // 
            this.dgvSeferler.AutoGenerateColumns = false;
            this.dgvSeferler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSeferler.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ıdDataGridViewTextBoxColumn,
            this.nerdenDataGridViewTextBoxColumn,
            this.nereyeDataGridViewTextBoxColumn,
            this.gidistarihiDataGridViewTextBoxColumn,
            this.fiyatDataGridViewTextBoxColumn,
            this.saatDataGridViewTextBoxColumn,
            this.otobusIdDataGridViewTextBoxColumn});
            this.dgvSeferler.DataSource = this.seferlerBindingSource;
            this.dgvSeferler.Location = new System.Drawing.Point(48, 13);
            this.dgvSeferler.Margin = new System.Windows.Forms.Padding(4);
            this.dgvSeferler.Name = "dgvSeferler";
            this.dgvSeferler.RowHeadersWidth = 51;
            this.dgvSeferler.Size = new System.Drawing.Size(983, 245);
            this.dgvSeferler.TabIndex = 0;
            this.dgvSeferler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSeferler_CellClick);
            this.dgvSeferler.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSeferler_CellContentClick);
            this.dgvSeferler.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSeferler_CellContentDoubleClick);
            // 
            // ıdDataGridViewTextBoxColumn
            // 
            this.ıdDataGridViewTextBoxColumn.DataPropertyName = "Id";
            this.ıdDataGridViewTextBoxColumn.HeaderText = "Id";
            this.ıdDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.ıdDataGridViewTextBoxColumn.Name = "ıdDataGridViewTextBoxColumn";
            this.ıdDataGridViewTextBoxColumn.Width = 125;
            // 
            // nerdenDataGridViewTextBoxColumn
            // 
            this.nerdenDataGridViewTextBoxColumn.DataPropertyName = "Nerden";
            this.nerdenDataGridViewTextBoxColumn.HeaderText = "Nerden";
            this.nerdenDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.nerdenDataGridViewTextBoxColumn.Name = "nerdenDataGridViewTextBoxColumn";
            this.nerdenDataGridViewTextBoxColumn.Width = 125;
            // 
            // nereyeDataGridViewTextBoxColumn
            // 
            this.nereyeDataGridViewTextBoxColumn.DataPropertyName = "Nereye";
            this.nereyeDataGridViewTextBoxColumn.HeaderText = "Nereye";
            this.nereyeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.nereyeDataGridViewTextBoxColumn.Name = "nereyeDataGridViewTextBoxColumn";
            this.nereyeDataGridViewTextBoxColumn.Width = 125;
            // 
            // gidistarihiDataGridViewTextBoxColumn
            // 
            this.gidistarihiDataGridViewTextBoxColumn.DataPropertyName = "Gidis_tarihi";
            this.gidistarihiDataGridViewTextBoxColumn.HeaderText = "Gidis_tarihi";
            this.gidistarihiDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.gidistarihiDataGridViewTextBoxColumn.Name = "gidistarihiDataGridViewTextBoxColumn";
            this.gidistarihiDataGridViewTextBoxColumn.Width = 125;
            // 
            // fiyatDataGridViewTextBoxColumn
            // 
            this.fiyatDataGridViewTextBoxColumn.DataPropertyName = "Fiyat";
            this.fiyatDataGridViewTextBoxColumn.HeaderText = "Fiyat";
            this.fiyatDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.fiyatDataGridViewTextBoxColumn.Name = "fiyatDataGridViewTextBoxColumn";
            this.fiyatDataGridViewTextBoxColumn.Width = 125;
            // 
            // saatDataGridViewTextBoxColumn
            // 
            this.saatDataGridViewTextBoxColumn.DataPropertyName = "Saat";
            this.saatDataGridViewTextBoxColumn.HeaderText = "Saat";
            this.saatDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.saatDataGridViewTextBoxColumn.Name = "saatDataGridViewTextBoxColumn";
            this.saatDataGridViewTextBoxColumn.Width = 125;
            // 
            // otobusIdDataGridViewTextBoxColumn
            // 
            this.otobusIdDataGridViewTextBoxColumn.DataPropertyName = "OtobusId";
            this.otobusIdDataGridViewTextBoxColumn.HeaderText = "OtobusId";
            this.otobusIdDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.otobusIdDataGridViewTextBoxColumn.Name = "otobusIdDataGridViewTextBoxColumn";
            this.otobusIdDataGridViewTextBoxColumn.Width = 125;
            // 
            // seferlerBindingSource
            // 
            this.seferlerBindingSource.DataMember = "Seferler";
            this.seferlerBindingSource.DataSource = this.otomasyonDataSet;
            // 
            // otomasyonDataSet
            // 
            this.otomasyonDataSet.DataSetName = "otomasyonDataSet";
            this.otomasyonDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(894, 677);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(137, 28);
            this.button1.TabIndex = 1;
            this.button1.Text = "ÖDE";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btn1
            // 
            this.btn1.Location = new System.Drawing.Point(128, 196);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(44, 44);
            this.btn1.TabIndex = 2;
            this.btn1.Text = "1";
            this.btn1.UseVisualStyleBackColor = true;
            // 
            // btn2
            // 
            this.btn2.Location = new System.Drawing.Point(201, 196);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(44, 44);
            this.btn2.TabIndex = 3;
            this.btn2.Text = "2";
            this.btn2.UseVisualStyleBackColor = true;
            // 
            // btn3
            // 
            this.btn3.Location = new System.Drawing.Point(272, 196);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(44, 44);
            this.btn3.TabIndex = 4;
            this.btn3.Text = "3";
            this.btn3.UseVisualStyleBackColor = true;
            // 
            // btn4
            // 
            this.btn4.Location = new System.Drawing.Point(339, 196);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(44, 44);
            this.btn4.TabIndex = 5;
            this.btn4.Text = "4";
            this.btn4.UseVisualStyleBackColor = true;
            // 
            // btn5
            // 
            this.btn5.Location = new System.Drawing.Point(416, 196);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(44, 44);
            this.btn5.TabIndex = 6;
            this.btn5.Text = "5";
            this.btn5.UseVisualStyleBackColor = true;
            // 
            // btn6
            // 
            this.btn6.Location = new System.Drawing.Point(488, 196);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(44, 44);
            this.btn6.TabIndex = 7;
            this.btn6.Text = "6";
            this.btn6.UseVisualStyleBackColor = true;
            // 
            // btn7
            // 
            this.btn7.Location = new System.Drawing.Point(569, 196);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(44, 44);
            this.btn7.TabIndex = 8;
            this.btn7.Text = "7";
            this.btn7.UseVisualStyleBackColor = true;
            // 
            // btn9
            // 
            this.btn9.Location = new System.Drawing.Point(128, 20);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(44, 44);
            this.btn9.TabIndex = 9;
            this.btn9.Text = "9";
            this.btn9.UseVisualStyleBackColor = true;
            // 
            // btn10
            // 
            this.btn10.Location = new System.Drawing.Point(128, 76);
            this.btn10.Name = "btn10";
            this.btn10.Size = new System.Drawing.Size(44, 44);
            this.btn10.TabIndex = 10;
            this.btn10.Text = "10";
            this.btn10.UseVisualStyleBackColor = true;
            // 
            // btn11
            // 
            this.btn11.Location = new System.Drawing.Point(201, 20);
            this.btn11.Name = "btn11";
            this.btn11.Size = new System.Drawing.Size(44, 44);
            this.btn11.TabIndex = 11;
            this.btn11.Text = "11";
            this.btn11.UseVisualStyleBackColor = true;
            // 
            // btn12
            // 
            this.btn12.Location = new System.Drawing.Point(201, 76);
            this.btn12.Name = "btn12";
            this.btn12.Size = new System.Drawing.Size(44, 44);
            this.btn12.TabIndex = 12;
            this.btn12.Text = "12";
            this.btn12.UseVisualStyleBackColor = true;
            // 
            // btn13
            // 
            this.btn13.Location = new System.Drawing.Point(272, 20);
            this.btn13.Name = "btn13";
            this.btn13.Size = new System.Drawing.Size(44, 44);
            this.btn13.TabIndex = 13;
            this.btn13.Text = "13";
            this.btn13.UseVisualStyleBackColor = true;
            // 
            // btn14
            // 
            this.btn14.Location = new System.Drawing.Point(272, 76);
            this.btn14.Name = "btn14";
            this.btn14.Size = new System.Drawing.Size(44, 44);
            this.btn14.TabIndex = 14;
            this.btn14.Text = "14";
            this.btn14.UseVisualStyleBackColor = true;
            // 
            // btn15
            // 
            this.btn15.Location = new System.Drawing.Point(339, 20);
            this.btn15.Name = "btn15";
            this.btn15.Size = new System.Drawing.Size(44, 44);
            this.btn15.TabIndex = 15;
            this.btn15.Text = "15";
            this.btn15.UseVisualStyleBackColor = true;
            // 
            // btn16
            // 
            this.btn16.Location = new System.Drawing.Point(339, 76);
            this.btn16.Name = "btn16";
            this.btn16.Size = new System.Drawing.Size(44, 44);
            this.btn16.TabIndex = 16;
            this.btn16.Text = "16";
            this.btn16.UseVisualStyleBackColor = true;
            // 
            // btn17
            // 
            this.btn17.Location = new System.Drawing.Point(488, 20);
            this.btn17.Name = "btn17";
            this.btn17.Size = new System.Drawing.Size(44, 44);
            this.btn17.TabIndex = 17;
            this.btn17.Text = "17";
            this.btn17.UseVisualStyleBackColor = true;
            // 
            // btn18
            // 
            this.btn18.Location = new System.Drawing.Point(488, 76);
            this.btn18.Name = "btn18";
            this.btn18.Size = new System.Drawing.Size(44, 44);
            this.btn18.TabIndex = 18;
            this.btn18.Text = "18";
            this.btn18.UseVisualStyleBackColor = true;
            // 
            // btn19
            // 
            this.btn19.Location = new System.Drawing.Point(569, 20);
            this.btn19.Name = "btn19";
            this.btn19.Size = new System.Drawing.Size(44, 44);
            this.btn19.TabIndex = 19;
            this.btn19.Text = "19";
            this.btn19.UseVisualStyleBackColor = true;
            // 
            // btn20
            // 
            this.btn20.Location = new System.Drawing.Point(569, 76);
            this.btn20.Name = "btn20";
            this.btn20.Size = new System.Drawing.Size(44, 44);
            this.btn20.TabIndex = 20;
            this.btn20.Text = "20";
            this.btn20.UseVisualStyleBackColor = true;
            // 
            // btn21
            // 
            this.btn21.Location = new System.Drawing.Point(639, 20);
            this.btn21.Name = "btn21";
            this.btn21.Size = new System.Drawing.Size(44, 44);
            this.btn21.TabIndex = 21;
            this.btn21.Text = "21";
            this.btn21.UseVisualStyleBackColor = true;
            // 
            // btn22
            // 
            this.btn22.Location = new System.Drawing.Point(639, 76);
            this.btn22.Name = "btn22";
            this.btn22.Size = new System.Drawing.Size(44, 44);
            this.btn22.TabIndex = 22;
            this.btn22.Text = "22";
            this.btn22.UseVisualStyleBackColor = true;
            // 
            // btn8
            // 
            this.btn8.Location = new System.Drawing.Point(639, 196);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(44, 44);
            this.btn8.TabIndex = 23;
            this.btn8.Text = "8";
            this.btn8.UseVisualStyleBackColor = true;
            // 
            // pnlKoltuklar
            // 
            this.pnlKoltuklar.Controls.Add(this.pictureBox2);
            this.pnlKoltuklar.Controls.Add(this.pictureBox1);
            this.pnlKoltuklar.Controls.Add(this.btn8);
            this.pnlKoltuklar.Controls.Add(this.btn22);
            this.pnlKoltuklar.Controls.Add(this.btn21);
            this.pnlKoltuklar.Controls.Add(this.btn20);
            this.pnlKoltuklar.Controls.Add(this.btn19);
            this.pnlKoltuklar.Controls.Add(this.btn18);
            this.pnlKoltuklar.Controls.Add(this.btn17);
            this.pnlKoltuklar.Controls.Add(this.btn16);
            this.pnlKoltuklar.Controls.Add(this.btn15);
            this.pnlKoltuklar.Controls.Add(this.btn14);
            this.pnlKoltuklar.Controls.Add(this.btn13);
            this.pnlKoltuklar.Controls.Add(this.btn12);
            this.pnlKoltuklar.Controls.Add(this.btn11);
            this.pnlKoltuklar.Controls.Add(this.btn10);
            this.pnlKoltuklar.Controls.Add(this.btn9);
            this.pnlKoltuklar.Controls.Add(this.btn7);
            this.pnlKoltuklar.Controls.Add(this.btn6);
            this.pnlKoltuklar.Controls.Add(this.btn5);
            this.pnlKoltuklar.Controls.Add(this.btn4);
            this.pnlKoltuklar.Controls.Add(this.btn3);
            this.pnlKoltuklar.Controls.Add(this.btn2);
            this.pnlKoltuklar.Controls.Add(this.btn1);
            this.pnlKoltuklar.Location = new System.Drawing.Point(185, 377);
            this.pnlKoltuklar.Name = "pnlKoltuklar";
            this.pnlKoltuklar.Size = new System.Drawing.Size(735, 259);
            this.pnlKoltuklar.TabIndex = 25;
            // 
            // seferlerTableAdapter
            // 
            this.seferlerTableAdapter.ClearBeforeFill = true;
            // 
            // radioKadin
            // 
            this.radioKadin.AutoSize = true;
            this.radioKadin.Location = new System.Drawing.Point(9, 29);
            this.radioKadin.Name = "radioKadin";
            this.radioKadin.Size = new System.Drawing.Size(62, 20);
            this.radioKadin.TabIndex = 26;
            this.radioKadin.TabStop = true;
            this.radioKadin.Text = "Kadın";
            this.radioKadin.UseVisualStyleBackColor = true;
            this.radioKadin.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioErkek
            // 
            this.radioErkek.AutoSize = true;
            this.radioErkek.Location = new System.Drawing.Point(109, 29);
            this.radioErkek.Name = "radioErkek";
            this.radioErkek.Size = new System.Drawing.Size(63, 20);
            this.radioErkek.TabIndex = 27;
            this.radioErkek.TabStop = true;
            this.radioErkek.Text = "Erkek";
            this.radioErkek.UseVisualStyleBackColor = true;
            this.radioErkek.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioKadin);
            this.groupBox1.Controls.Add(this.radioErkek);
            this.groupBox1.Location = new System.Drawing.Point(185, 291);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(188, 61);
            this.groupBox1.TabIndex = 28;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Cinsiyet";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(39, 193);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(42, 47);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 24;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(385, 39);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(102, 63);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 25;
            this.pictureBox2.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Location = new System.Drawing.Point(210, 377);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(75, 10);
            this.panel1.TabIndex = 26;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel2.Location = new System.Drawing.Point(581, 377);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(75, 10);
            this.panel2.TabIndex = 27;
            // 
            // Form6
            // 
            this.AcceptButton = this.button1;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 718);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.pnlKoltuklar);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dgvSeferler);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form6";
            this.Text = "Bilet Al";
            this.Load += new System.EventHandler(this.Form6_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSeferler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.seferlerBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.otomasyonDataSet)).EndInit();
            this.pnlKoltuklar.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSeferler;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.Button btn10;
        private System.Windows.Forms.Button btn11;
        private System.Windows.Forms.Button btn12;
        private System.Windows.Forms.Button btn13;
        private System.Windows.Forms.Button btn14;
        private System.Windows.Forms.Button btn15;
        private System.Windows.Forms.Button btn16;
        private System.Windows.Forms.Button btn17;
        private System.Windows.Forms.Button btn18;
        private System.Windows.Forms.Button btn19;
        private System.Windows.Forms.Button btn20;
        private System.Windows.Forms.Button btn21;
        private System.Windows.Forms.Button btn22;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Panel pnlKoltuklar;
        private otomasyonDataSet otomasyonDataSet;
        private System.Windows.Forms.BindingSource seferlerBindingSource;
        private otomasyonDataSetTableAdapters.SeferlerTableAdapter seferlerTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn ıdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nerdenDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nereyeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn yolculukSekliDataGridViewCheckBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn gidistarihiDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn donustarihiDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn fiyatDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn saatDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn otobusIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.RadioButton radioKadin;
        private System.Windows.Forms.RadioButton radioErkek;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
    }
}