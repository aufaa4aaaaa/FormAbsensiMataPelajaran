namespace FormAbsensiMataPelajaran
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            comboBoxStatus = new ComboBox();
            btnTambah = new Button();
            btnHapus = new Button();
            btnKeluar = new Button();
            dataGridView1 = new DataGridView();
            colNama = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            label4 = new Label();
            txtNama = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(210, 34);
            label1.Name = "label1";
            label1.Size = new Size(387, 38);
            label1.TabIndex = 0;
            label1.Text = "ABSENSI MATA PELAJARAN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(39, 119);
            label2.Name = "label2";
            label2.Size = new Size(171, 28);
            label2.TabIndex = 1;
            label2.Text = "Nama Siswa          :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(39, 176);
            label3.Name = "label3";
            label3.Size = new Size(172, 28);
            label3.TabIndex = 2;
            label3.Text = "Status Kehadiran  :";
            // 
            // comboBoxStatus
            // 
            comboBoxStatus.FormattingEnabled = true;
            comboBoxStatus.Items.AddRange(new object[] { "Hadir", "Izin", "Sakit", "Alpha" });
            comboBoxStatus.Location = new Point(251, 176);
            comboBoxStatus.Name = "comboBoxStatus";
            comboBoxStatus.Size = new Size(306, 33);
            comboBoxStatus.TabIndex = 3;
            comboBoxStatus.Text = "Kehadiran";
            // 
            // btnTambah
            // 
            btnTambah.Location = new Point(39, 257);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(112, 34);
            btnTambah.TabIndex = 4;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = true;
            btnTambah.Click += btnTambah_Click;
            // 
            // btnHapus
            // 
            btnHapus.Location = new Point(321, 257);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(112, 34);
            btnHapus.TabIndex = 5;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = true;
            btnHapus.Click += btnHapus_Click;
            // 
            // btnKeluar
            // 
            btnKeluar.Location = new Point(532, 257);
            btnKeluar.Name = "btnKeluar";
            btnKeluar.Size = new Size(112, 34);
            btnKeluar.TabIndex = 6;
            btnKeluar.Text = "Keluar";
            btnKeluar.UseVisualStyleBackColor = true;
            btnKeluar.Click += btnKeluar_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colNama, colStatus });
            dataGridView1.Location = new Point(85, 357);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(361, 260);
            dataGridView1.TabIndex = 7;
            // 
            // colNama
            // 
            colNama.HeaderText = "Nama";
            colNama.MinimumWidth = 8;
            colNama.Name = "colNama";
            colNama.ReadOnly = true;
            colNama.Width = 150;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status Kehadiran";
            colStatus.MinimumWidth = 8;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.Width = 150;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(52, 311);
            label4.Name = "label4";
            label4.Size = new Size(159, 28);
            label4.TabIndex = 8;
            label4.Text = "Data Absensi   :";
            // 
            // txtNama
            // 
            txtNama.Location = new Point(251, 119);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(306, 31);
            txtNama.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 640);
            Controls.Add(txtNama);
            Controls.Add(label4);
            Controls.Add(dataGridView1);
            Controls.Add(btnKeluar);
            Controls.Add(btnHapus);
            Controls.Add(btnTambah);
            Controls.Add(comboBoxStatus);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox comboBoxStatus;
        private Button btnTambah;
        private Button btnHapus;
        private Button btnKeluar;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn colNama;
        private DataGridViewTextBoxColumn colStatus;
        private Label label4;
        private TextBox txtNama;
    }
}
