using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Buoi_4.FormNhanVien;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Buoi_4
{
    public partial class Form1 : Form
    {
        List<NhanVien> ds = new List<NhanVien>();
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            if (ds.Count == 0)  
            {
                ds.Add(new NhanVien { MSNV = "NV001", TenNV = "Nguyen Van A", LuongCB = 5000000 });
                ds.Add(new NhanVien { MSNV = "NV002", TenNV = "Tran Thi B", LuongCB = 6500000 });
                ds.Add(new NhanVien { MSNV = "NV003", TenNV = "Le Van C", LuongCB = 7200000 });
                ds.Add(new NhanVien { MSNV = "NV004", TenNV = "Pham Thi D", LuongCB = 8000000 });
                ds.Add(new NhanVien { MSNV = "NV005", TenNV = "Hoang Van E", LuongCB = 5500000 });
            }

            dgvNV.AutoGenerateColumns = true;
            dgvNV.DataSource = ds;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormNhanVien f = new FormNhanVien();
            f.IsEdit = false;

            if (f.ShowDialog() == DialogResult.OK)
            {
                ds.Add(f.DuLieu);
                dgvNV.DataSource = null;
                dgvNV.DataSource = ds;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dgvNV.CurrentRow == null) return;

            int index = dgvNV.CurrentRow.Index;
            NhanVien nv = ds[index];

            FormNhanVien f = new FormNhanVien();
            f.IsEdit = true;
            f.DuLieu = new NhanVien
            {
                MSNV = nv.MSNV,
                TenNV = nv.TenNV,
                LuongCB = nv.LuongCB
            };

            if (f.ShowDialog() == DialogResult.OK)
            {
                ds[index] = f.DuLieu;
                dgvNV.DataSource = null;
                dgvNV.DataSource = ds;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dgvNV.CurrentRow == null) return;

            int index = dgvNV.CurrentRow.Index;

            ds.RemoveAt(index);

            dgvNV.DataSource = null;
            dgvNV.DataSource = ds;
        }

        private void dgvNV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
