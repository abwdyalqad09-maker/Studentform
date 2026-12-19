namespace Studentform
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.txtID = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.dtpBirth = new System.Windows.Forms.DateTimePicker();
            this.numAvg = new System.Windows.Forms.NumericUpDown();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.cmbMajor = new System.Windows.Forms.ComboBox();
            this.cmbCity = new System.Windows.Forms.ComboBox();
            this.chkArabic = new System.Windows.Forms.CheckBox();
            this.chkEnglish = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.FillDGV = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.numAvg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FillDGV)).BeginInit();
            this.SuspendLayout();
            System.Windows.Forms.Label l1 = new System.Windows.Forms.Label(); l1.Text = "رقم الطالب"; l1.Location = new System.Drawing.Point(500, 20);
            System.Windows.Forms.Label l2 = new System.Windows.Forms.Label(); l2.Text = "اسم الطالب"; l2.Location = new System.Drawing.Point(500, 55);
            System.Windows.Forms.Label l3 = new System.Windows.Forms.Label(); l3.Text = "تاريخ الميلاد"; l3.Location = new System.Drawing.Point(500, 90);
            System.Windows.Forms.Label l4 = new System.Windows.Forms.Label(); l4.Text = "المعدل"; l4.Location = new System.Drawing.Point(500, 125);
            System.Windows.Forms.Label l5 = new System.Windows.Forms.Label(); l5.Text = "الجنس"; l5.Location = new System.Drawing.Point(500, 160);
            System.Windows.Forms.Label l6 = new System.Windows.Forms.Label(); l6.Text = "التخصص"; l6.Location = new System.Drawing.Point(500, 195);
            System.Windows.Forms.Label l7 = new System.Windows.Forms.Label(); l7.Text = "المدينة"; l7.Location = new System.Drawing.Point(500, 230);
            System.Windows.Forms.Label l8 = new System.Windows.Forms.Label(); l8.Text = "اللغات"; l8.Location = new System.Drawing.Point(500, 265);
            System.Windows.Forms.Label title = new System.Windows.Forms.Label(); title.Text = "بيانات الطالب"; title.Font = new System.Drawing.Font("Tahoma", 14, System.Drawing.FontStyle.Bold); title.Location = new System.Drawing.Point(250, 5);
            this.txtID.Location = new System.Drawing.Point(150, 20); this.txtID.Width = 300;
            this.txtName.Location = new System.Drawing.Point(150, 55); this.txtName.Width = 300;
            this.dtpBirth.Location = new System.Drawing.Point(150, 90); this.dtpBirth.Width = 300;
            this.numAvg.Location = new System.Drawing.Point(150, 125); this.numAvg.Value = 70;
            this.radioButton1.Text = "ذكر"; this.radioButton1.Location = new System.Drawing.Point(350, 160);
            this.radioButton2.Text = "انثى"; this.radioButton2.Location = new System.Drawing.Point(200, 160);
            this.cmbMajor.Location = new System.Drawing.Point(150, 195); this.cmbMajor.Width = 300; this.cmbMajor.Items.AddRange(new object[] { "حاسوب", "محاسبة", "ادارة", "تمريض" });
            this.cmbCity.Location = new System.Drawing.Point(150, 230); this.cmbCity.Width = 300; this.cmbCity.Items.AddRange(new object[] { "غزة", "خانيونس", "رفح", "الشمال" });
            this.chkArabic.Text = "اللغة العربية"; this.chkArabic.Location = new System.Drawing.Point(350, 265);
            this.chkEnglish.Text = "اللغة الانجليزية"; this.chkEnglish.Location = new System.Drawing.Point(180, 265);
            this.btnSave.Text = "حفظ"; this.btnSave.Location = new System.Drawing.Point(350, 300); this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnDelete.Text = "حذف"; this.btnDelete.Location = new System.Drawing.Point(250, 300); this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnNew.Text = "جديد"; this.btnNew.Location = new System.Drawing.Point(150, 300); this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            this.FillDGV.Location = new System.Drawing.Point(20, 340); this.FillDGV.Size = new System.Drawing.Size(600, 150); this.FillDGV.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.FillDGV_CellClick);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { l1, l2, l3, l4, l5, l6, l7, l8, title, txtID, txtName, dtpBirth, numAvg, radioButton1, radioButton2, cmbMajor, cmbCity, chkArabic, chkEnglish, btnSave, btnDelete, btnNew, FillDGV });
            this.Text = "بيانات الطالب"; this.RightToLeft = System.Windows.Forms.RightToLeft.Yes; this.ClientSize = new System.Drawing.Size(640, 510);
            ((System.ComponentModel.ISupportInitialize)(this.numAvg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FillDGV)).EndInit();
            this.ResumeLayout(false);
        }
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.DateTimePicker dtpBirth;
        private System.Windows.Forms.NumericUpDown numAvg;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.ComboBox cmbMajor;
        private System.Windows.Forms.ComboBox cmbCity;
        private System.Windows.Forms.CheckBox chkArabic;
        private System.Windows.Forms.CheckBox chkEnglish;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.DataGridView FillDGV;
    }
}
