using System;
using System.Windows.Forms;

namespace baitapbuoi4 {
    public partial class FormNhanVien : Form {
        public Employee Employee {get; private set;}
        public FormNhanVien(Employee emp=null){
            InitializeComponent();
            if(emp!=null){
                txtMSNV.Text=emp.MSNV;
                txtTenNV.Text=emp.TenNV;
                txtLuongCB.Text=emp.LuongCB.ToString();
                Employee=emp;
            } else Employee=new Employee();
        }
        private void btnDongY_Click(object sender,EventArgs e){
            Employee.MSNV=txtMSNV.Text;
            Employee.TenNV=txtTenNV.Text;
            Employee.LuongCB=decimal.Parse(txtLuongCB.Text);
            DialogResult=DialogResult.OK;
        }
        private void btnBoQua_Click(object sender,EventArgs e){
            DialogResult=DialogResult.Cancel;
        }
    }
}
