using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Buoi_4
{
    public partial class FormNhanVien : Form
    {
        public class NhanVien
        {
            public string MSNV { get; set; }
            public string TenNV { get; set; }
            public double LuongCB { get; set; }
            //public string MSNV { get; internal set; }
        }
        public FormNhanVien()
        {
            InitializeComponent();
            
        }
        public NhanVien DuLieu { get; set; }
        public bool IsEdit { get; set; } = false;
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            
            if (IsEdit && DuLieu != null)
            {
                txtMSNV.Text = DuLieu.MSNV;
                txtTenNV.Text = DuLieu.TenNV;
                txtLuongCB.Text = DuLieu.LuongCB.ToString();
            
            }

        }

        private void btnYes_Click(object sender, EventArgs e)
        {
            
            if (DuLieu == null)
                DuLieu = new NhanVien();

            DuLieu.MSNV = txtMSNV.Text;
            DuLieu.TenNV = txtTenNV.Text;
            DuLieu.LuongCB = double.Parse(txtLuongCB.Text);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }

}
