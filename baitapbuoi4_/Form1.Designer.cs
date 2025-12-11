namespace baitapbuoi4 {
    partial class Form1 {
        private System.ComponentModel.IContainer components=null;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnThem,btnSua,btnXoa,btnDong;

        protected override void Dispose(bool disposing){
            if(disposing && components!=null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dataGridView1 = new System.Windows.Forms.DataGridView();
            btnThem = new System.Windows.Forms.Button();
            btnSua = new System.Windows.Forms.Button();
            btnXoa = new System.Windows.Forms.Button();
            btnDong = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeight = 34;
            dataGridView1.Location = new System.Drawing.Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new System.Drawing.Size(453, 350);
            dataGridView1.TabIndex = 0;
            // 
            // btnThem
            // 
            btnThem.Location = new System.Drawing.Point(488, 22);
            btnThem.Name = "btnThem";
            btnThem.Size = new System.Drawing.Size(75, 31);
            btnThem.TabIndex = 1;
            btnThem.Text = "Thêm";
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new System.Drawing.Point(488, 71);
            btnSua.Name = "btnSua";
            btnSua.Size = new System.Drawing.Size(75, 33);
            btnSua.TabIndex = 2;
            btnSua.Text = "Sửa";
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new System.Drawing.Point(488, 122);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new System.Drawing.Size(75, 33);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;
            // 
            // btnDong
            // 
            btnDong.Location = new System.Drawing.Point(488, 176);
            btnDong.Name = "btnDong";
            btnDong.Size = new System.Drawing.Size(75, 33);
            btnDong.TabIndex = 4;
            btnDong.Text = "Đóng";
            btnDong.Click += btnDong_Click;
            // 
            // Form1
            // 
            ClientSize = new System.Drawing.Size(682, 463);
            Controls.Add(dataGridView1);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnDong);
            Name = "Form1";
            Text = "Quản lý nhân viên";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }
    }
}
