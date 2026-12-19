using System;
using System.Data;
using System.Windows.Forms;

namespace Studentform
{
    public partial class Form1 : Form
    {
        DataTable dt = new DataTable();
        public Form1()
        {
            InitializeComponent();
            dt.Columns.Add("الرقم");
            dt.Columns.Add("اسم الطالب");
            dt.Columns.Add("ت.ميلاد");
            dt.Columns.Add("المعدل");
            dt.Columns.Add("الجنس");
            dt.Columns.Add("عربي");
            dt.Columns.Add("انجليزي");
            FillDGV.DataSource = dt;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            string gender = radioButton1.Checked ? "ذكر" : "انثى";
            dt.Rows.Add(txtID.Text, txtName.Text, dtpBirth.Value.ToShortDateString(),
                numAvg.Value, gender,
                chkArabic.Checked ? "نعم" : "لا",
                chkEnglish.Checked ? "نعم" : "لا");
            ClearForm();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (FillDGV.CurrentRow != null)
                FillDGV.Rows.Remove(FillDGV.CurrentRow);
        }
        private void btnNew_Click(object sender, EventArgs e) { ClearForm(); }
        void ClearForm()
        {
            txtID.Clear(); txtName.Clear(); numAvg.Value = 70; txtID.Focus();
        }
        private void FillDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtID.Text = FillDGV.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtName.Text = FillDGV.Rows[e.RowIndex].Cells[1].Value.ToString();
            }
        }
    }
}
