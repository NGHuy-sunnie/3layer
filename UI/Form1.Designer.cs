namespace UI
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnThem = new Button();
            dgvSinhVien = new DataGridView();
            btnXoa = new Button();
            btnSua = new Button();
            txtName = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtDiem = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(255, 192, 192);
            btnThem.Location = new Point(111, 209);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(138, 102);
            btnThem.TabIndex = 1;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.BackgroundColor = Color.FromArgb(255, 128, 255);
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Location = new Point(111, 355);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.RowHeadersWidth = 62;
            dgvSinhVien.Size = new Size(586, 371);
            dgvSinhVien.TabIndex = 2;
            dgvSinhVien.CellContentClick += dgvSinhVien_CellContentClick;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Blue;
            btnXoa.Location = new Point(559, 209);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(138, 102);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(255, 128, 128);
            btnSua.Location = new Point(330, 209);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(138, 102);
            btnSua.TabIndex = 4;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(210, 29);
            txtName.Name = "txtName";
            txtName.Size = new Size(225, 31);
            txtName.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(111, 29);
            label1.Name = "label1";
            label1.Size = new Size(93, 25);
            label1.TabIndex = 7;
            label1.Text = "Họ và tên:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(111, 94);
            label2.Name = "label2";
            label2.Size = new Size(146, 25);
            label2.TabIndex = 8;
            label2.Text = "Điểm trung bình:";
            // 
            // txtDiem
            // 
            txtDiem.Location = new Point(264, 94);
            txtDiem.Name = "txtDiem";
            txtDiem.Size = new Size(204, 31);
            txtDiem.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(753, 758);
            Controls.Add(txtDiem);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtName);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(dgvSinhVien);
            Controls.Add(btnThem);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Quản lý sinh viên ";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnThem;
        private DataGridView dgvSinhVien;
        private Button btnXoa;
        private Button btnSua;
        private TextBox txtName;
        private Label label1;
        private Label label2;
        private TextBox txtDiem;
    }
}