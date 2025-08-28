using System;
using System.Windows.Forms;

namespace FormAbsensiMataPelajaran
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            comboBoxStatus.Items.Add("Hadir");
            comboBoxStatus.Items.Add("Izin");
            comboBoxStatus.Items.Add("Sakit");
            comboBoxStatus.Items.Add("Alpha");

            comboBoxStatus.SelectedIndex = 0; 

            dataGridView1.ColumnCount = 2;
            dataGridView1.Columns[0].Name = "Nama";
            dataGridView1.Columns[1].Name = "Status Kehadiran";
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            string nama = txtNama.Text.Trim();
            string status = comboBoxStatus.SelectedItem.ToString();

            if (string.IsNullOrEmpty(nama))
            {
                MessageBox.Show("Nama siswa tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dataGridView1.Rows.Add(nama, status);

            txtNama.Clear();
            comboBoxStatus.SelectedIndex = 0;
            txtNama.Focus();
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                {
                    dataGridView1.Rows.Remove(row);
                }
            }
            else
            {
                MessageBox.Show("Pilih baris yang ingin dihapus!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
