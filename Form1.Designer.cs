namespace QLXETNGHIEM
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            grpNhanVien = new GroupBox();
            btnTim = new Button();
            txtCCCD = new TextBox();
            label2 = new Label();
            grpXetNghiem = new GroupBox();
            btnCapNhat = new Button();
            cboCongTy = new ComboBox();
            label5 = new Label();
            radDuongTinh = new RadioButton();
            radAmTinh = new RadioButton();
            label4 = new Label();
            txtSoLanXN = new TextBox();
            lbl = new Label();
            txtHoTen = new TextBox();
            lblHoTen = new Label();
            label3 = new Label();
            dgvNhanVien = new DataGridView();
            collID = new DataGridViewTextBoxColumn();
            colHoTen = new DataGridViewTextBoxColumn();
            colSoLanXN = new DataGridViewTextBoxColumn();
            colKetQua = new DataGridViewTextBoxColumn();
            label6 = new Label();
            grpNhanVien.SuspendLayout();
            grpXetNghiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(82, 145);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(0, 20);
            label1.TabIndex = 0;
            // 
            // grpNhanVien
            // 
            grpNhanVien.Controls.Add(btnTim);
            grpNhanVien.Controls.Add(txtCCCD);
            grpNhanVien.Controls.Add(label2);
            grpNhanVien.Location = new System.Drawing.Point(5, 110);
            grpNhanVien.Name = "grpNhanVien";
            grpNhanVien.Size = new System.Drawing.Size(329, 94);
            grpNhanVien.TabIndex = 1;
            grpNhanVien.TabStop = false;
            grpNhanVien.Text = "Thông tin nhân viên ";
            // 
            // btnTim
            // 
            btnTim.Location = new System.Drawing.Point(233, 41);
            btnTim.Name = "btnTim";
            btnTim.Size = new System.Drawing.Size(94, 29);
            btnTim.TabIndex = 2;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // 
            // txtCCCD
            // 
            txtCCCD.Location = new System.Drawing.Point(102, 41);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.Size = new System.Drawing.Size(125, 27);
            txtCCCD.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(0, 44);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(97, 20);
            label2.TabIndex = 0;
            label2.Text = "CCCD/CMND";
            // 
            // grpXetNghiem
            // 
            grpXetNghiem.Controls.Add(btnCapNhat);
            grpXetNghiem.Controls.Add(cboCongTy);
            grpXetNghiem.Controls.Add(label5);
            grpXetNghiem.Controls.Add(radDuongTinh);
            grpXetNghiem.Controls.Add(radAmTinh);
            grpXetNghiem.Controls.Add(label4);
            grpXetNghiem.Controls.Add(txtSoLanXN);
            grpXetNghiem.Controls.Add(lbl);
            grpXetNghiem.Controls.Add(txtHoTen);
            grpXetNghiem.Controls.Add(lblHoTen);
            grpXetNghiem.Enabled = false;
            grpXetNghiem.Location = new System.Drawing.Point(5, 210);
            grpXetNghiem.Name = "grpXetNghiem";
            grpXetNghiem.Size = new System.Drawing.Size(329, 295);
            grpXetNghiem.TabIndex = 2;
            grpXetNghiem.TabStop = false;
            grpXetNghiem.Text = "Thông tin xét nghiệm ";
            // 
            // btnCapNhat
            // 
            btnCapNhat.Location = new System.Drawing.Point(79, 271);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new System.Drawing.Size(94, 29);
            btnCapNhat.TabIndex = 9;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // cboCongTy
            // 
            cboCongTy.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCongTy.FormattingEnabled = true;
            cboCongTy.Location = new System.Drawing.Point(102, 222);
            cboCongTy.Name = "cboCongTy";
            cboCongTy.Size = new System.Drawing.Size(151, 28);
            cboCongTy.TabIndex = 8;
            cboCongTy.Enter += cboCongTy_Enter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(29, 221);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(60, 20);
            label5.TabIndex = 7;
            label5.Text = "Công ty";
            // 
            // radDuongTinh
            // 
            radDuongTinh.AutoSize = true;
            radDuongTinh.Location = new System.Drawing.Point(77, 181);
            radDuongTinh.Name = "radDuongTinh";
            radDuongTinh.Size = new System.Drawing.Size(105, 24);
            radDuongTinh.TabIndex = 6;
            radDuongTinh.TabStop = true;
            radDuongTinh.Text = "Dương tính";
            radDuongTinh.UseVisualStyleBackColor = true;
            // 
            // radAmTinh
            // 
            radAmTinh.AutoSize = true;
            radAmTinh.Location = new System.Drawing.Point(79, 141);
            radAmTinh.Name = "radAmTinh";
            radAmTinh.Size = new System.Drawing.Size(82, 24);
            radAmTinh.TabIndex = 5;
            radAmTinh.TabStop = true;
            radAmTinh.Text = "Âm tính";
            radAmTinh.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(25, 136);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(29, 20);
            label4.TabIndex = 4;
            label4.Text = "KQ";
            // 
            // txtSoLanXN
            // 
            txtSoLanXN.Location = new System.Drawing.Point(75, 85);
            txtSoLanXN.Name = "txtSoLanXN";
            txtSoLanXN.ReadOnly = true;
            txtSoLanXN.Size = new System.Drawing.Size(125, 27);
            txtSoLanXN.TabIndex = 3;
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.Location = new System.Drawing.Point(16, 85);
            lbl.Name = "lbl";
            lbl.Size = new System.Drawing.Size(44, 20);
            lbl.TabIndex = 2;
            lbl.Text = "SLXN";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new System.Drawing.Point(77, 35);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new System.Drawing.Size(125, 27);
            txtHoTen.TabIndex = 1;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new System.Drawing.Point(11, 42);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new System.Drawing.Size(60, 20);
            lblHoTen.TabIndex = 0;
            lblHoTen.Text = "Họ Tên ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(0, 0);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(83, 20);
            label3.TabIndex = 3;
            label3.Text = "Chức năng ";
            // 
            // dgvNhanVien
            // 
            dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhanVien.Columns.AddRange(new DataGridViewColumn[] { collID, colHoTen, colSoLanXN, colKetQua });
            dgvNhanVien.Location = new System.Drawing.Point(340, 125);
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.RowHeadersWidth = 51;
            dgvNhanVien.Size = new System.Drawing.Size(600, 380);
            dgvNhanVien.TabIndex = 4;
            dgvNhanVien.CellContentClick += dgvNhanVien_CellContentClick;
            // 
            // collID
            // 
            collID.DataPropertyName = "ID";
            collID.HeaderText = "CMND/CCCD";
            collID.MinimumWidth = 6;
            collID.Name = "collID";
            collID.ReadOnly = true;
            collID.Width = 125;
            // 
            // colHoTen
            // 
            colHoTen.DataPropertyName = "HoTen";
            colHoTen.HeaderText = "Họ Tên ";
            colHoTen.MinimumWidth = 6;
            colHoTen.Name = "colHoTen";
            colHoTen.ReadOnly = true;
            colHoTen.Width = 125;
            // 
            // colSoLanXN
            // 
            colSoLanXN.DataPropertyName = "SoLanXN";
            colSoLanXN.HeaderText = "Số Lần XN";
            colSoLanXN.MinimumWidth = 6;
            colSoLanXN.Name = "colSoLanXN";
            colSoLanXN.ReadOnly = true;
            colSoLanXN.Width = 125;
            // 
            // colKetQua
            // 
            colKetQua.DataPropertyName = "AmTinh";
            colKetQua.HeaderText = "Kết quả ";
            colKetQua.MinimumWidth = 6;
            colKetQua.Name = "colKetQua";
            colKetQua.ReadOnly = true;
            colKetQua.Width = 125;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new System.Drawing.Point(411, 69);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(154, 20);
            label6.TabIndex = 5;
            label6.Text = "Thông tin xét nghiệm ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(882, 553);
            Controls.Add(label6);
            Controls.Add(dgvNhanVien);
            Controls.Add(label3);
            Controls.Add(grpXetNghiem);
            Controls.Add(grpNhanVien);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Quản lý xét nghiệm ";
            Load += Form1_Load;
            grpNhanVien.ResumeLayout(false);
            grpNhanVien.PerformLayout();
            grpXetNghiem.ResumeLayout(false);
            grpXetNghiem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox grpNhanVien;
        private Label label2;
        private TextBox txtCCCD;
        private Button btnTim;
        private GroupBox grpXetNghiem;
        private TextBox txtHoTen;
        private Label lblHoTen;
        private Label lbl;
        private Label label4;
        private TextBox txtSoLanXN;
        private Label label3;
        private Label label5;
        private RadioButton radDuongTinh;
        private RadioButton radAmTinh;
        private Button btnCapNhat;
        private DataGridView dgvNhanVien;
        private DataGridViewTextBoxColumn collID;
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colSoLanXN;
        private DataGridViewTextBoxColumn colKetQua;
        private Label label6;
        private ComboBox cboCongTy;
    }
}
