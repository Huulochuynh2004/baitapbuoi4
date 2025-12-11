namespace baitapbuoi4 {
    partial class FormNhanVien {
        private System.ComponentModel.IContainer components=null;
        private System.Windows.Forms.Label lblMSNV,lblTenNV,lblLuongCB;
        private System.Windows.Forms.TextBox txtMSNV,txtTenNV,txtLuongCB;
        private System.Windows.Forms.Button btnDongY,btnBoQua;

        protected override void Dispose(bool disposing){
            if(disposing && components!=null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblMSNV = new System.Windows.Forms.Label();
            lblTenNV = new System.Windows.Forms.Label();
            lblLuongCB = new System.Windows.Forms.Label();
            txtMSNV = new System.Windows.Forms.TextBox();
            txtTenNV = new System.Windows.Forms.TextBox();
            txtLuongCB = new System.Windows.Forms.TextBox();
            btnDongY = new System.Windows.Forms.Button();
            btnBoQua = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // lblMSNV
            // 
            lblMSNV.Location = new System.Drawing.Point(20, 28);
            lblMSNV.Name = "lblMSNV";
            lblMSNV.Size = new System.Drawing.Size(100, 23);
            lblMSNV.TabIndex = 0;
            lblMSNV.Text = "MSNV:";
            // 
            // lblTenNV
            // 
            lblTenNV.Location = new System.Drawing.Point(20, 71);
            lblTenNV.Name = "lblTenNV";
            lblTenNV.Size = new System.Drawing.Size(141, 23);
            lblTenNV.TabIndex = 2;
            lblTenNV.Text = "Tên nhân viên:";
            // 
            // lblLuongCB
            // 
            lblLuongCB.Location = new System.Drawing.Point(20, 121);
            lblLuongCB.Name = "lblLuongCB";
            lblLuongCB.Size = new System.Drawing.Size(163, 23);
            lblLuongCB.TabIndex = 4;
            lblLuongCB.Text = "Lương căn bản:";
            // 
            // txtMSNV
            // 
            txtMSNV.Location = new System.Drawing.Point(217, 20);
            txtMSNV.Name = "txtMSNV";
            txtMSNV.Size = new System.Drawing.Size(247, 31);
            txtMSNV.TabIndex = 1;
            // 
            // txtTenNV
            // 
            txtTenNV.Location = new System.Drawing.Point(217, 63);
            txtTenNV.Name = "txtTenNV";
            txtTenNV.Size = new System.Drawing.Size(247, 31);
            txtTenNV.TabIndex = 3;
            // 
            // txtLuongCB
            // 
            txtLuongCB.Location = new System.Drawing.Point(217, 113);
            txtLuongCB.Name = "txtLuongCB";
            txtLuongCB.Size = new System.Drawing.Size(247, 31);
            txtLuongCB.TabIndex = 5;
            // 
            // btnDongY
            // 
            btnDongY.Location = new System.Drawing.Point(189, 178);
            btnDongY.Name = "btnDongY";
            btnDongY.Size = new System.Drawing.Size(93, 35);
            btnDongY.TabIndex = 6;
            btnDongY.Text = "Đồng ý";
            btnDongY.Click += btnDongY_Click;
            // 
            // btnBoQua
            // 
            btnBoQua.Location = new System.Drawing.Point(411, 178);
            btnBoQua.Name = "btnBoQua";
            btnBoQua.Size = new System.Drawing.Size(87, 35);
            btnBoQua.TabIndex = 7;
            btnBoQua.Text = "Bỏ qua";
            btnBoQua.Click += btnBoQua_Click;
            // 
            // FormNhanVien
            // 
            ClientSize = new System.Drawing.Size(813, 414);
            Controls.Add(lblMSNV);
            Controls.Add(txtMSNV);
            Controls.Add(lblTenNV);
            Controls.Add(txtTenNV);
            Controls.Add(lblLuongCB);
            Controls.Add(txtLuongCB);
            Controls.Add(btnDongY);
            Controls.Add(btnBoQua);
            Name = "FormNhanVien";
            Text = "Nhân viên";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
