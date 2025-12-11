using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace baitapbuoi4 {
    public partial class Form1 : Form {
        BindingList<Employee> employees = new BindingList<Employee>();
        public Form1() {
            InitializeComponent();
            dataGridView1.DataSource = employees;
        }
        private void btnThem_Click(object sender, EventArgs e){
            var f = new FormNhanVien();
            if(f.ShowDialog()==DialogResult.OK) employees.Add(f.Employee);
        }
        private void btnSua_Click(object sender, EventArgs e){
            if(dataGridView1.CurrentRow==null) return;
            var emp = (Employee)dataGridView1.CurrentRow.DataBoundItem;
            var f = new FormNhanVien(emp);
            if(f.ShowDialog()==DialogResult.OK){
                dataGridView1.Refresh();
            }
        }
        private void btnXoa_Click(object sender, EventArgs e){
            if(dataGridView1.CurrentRow==null) return;
            employees.Remove((Employee)dataGridView1.CurrentRow.DataBoundItem);
        }
        private void btnDong_Click(object sender, EventArgs e){
            Close();
        }
    }
}
