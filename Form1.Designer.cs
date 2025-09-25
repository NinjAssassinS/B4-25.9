namespace WinFormsApp3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtStudentID = new TextBox();
            txtFullName = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            optMale = new RadioButton();
            optFemale = new RadioButton();
            txtAverageScore = new TextBox();
            btnUpdate = new Button();
            btnDelete = new Button();
            cmbFaculty = new ComboBox();
            dgvStudent = new DataGridView();
            lblMaleCount = new Label();
            lblFemaleCount = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvStudent).BeginInit();
            SuspendLayout();
            // 
            // txtStudentID
            // 
            txtStudentID.Location = new Point(164, 95);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.Size = new Size(100, 23);
            txtStudentID.TabIndex = 0;
            txtStudentID.TextChanged += txtStudentID_TextChanged;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(164, 132);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(178, 23);
            txtFullName.TabIndex = 0;
            txtFullName.TextChanged += txtFullName_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 25F);
            label2.ForeColor = SystemColors.HotTrack;
            label2.Location = new Point(245, 9);
            label2.Name = "label2";
            label2.Size = new Size(447, 46);
            label2.TabIndex = 2;
            label2.Text = "Quản Lý Thông Tin Sinh Viên";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(45, 72);
            label3.Name = "label3";
            label3.Size = new Size(114, 15);
            label3.TabIndex = 3;
            label3.Text = "Thông Tin Sinh Viên";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(48, 135);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 3;
            label4.Text = "Họ Tên";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(45, 165);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 3;
            label5.Text = "Giới Tính";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(48, 200);
            label6.Name = "label6";
            label6.Size = new Size(52, 15);
            label6.TabIndex = 3;
            label6.Text = "Điểm TB";
            label6.Click += label6_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(45, 238);
            label7.Name = "label7";
            label7.Size = new Size(87, 15);
            label7.TabIndex = 3;
            label7.Text = "Chuyên Ngành";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(45, 95);
            label8.Name = "label8";
            label8.Size = new Size(76, 15);
            label8.TabIndex = 3;
            label8.Text = "Mã Sinh Viên";
            // 
            // optMale
            // 
            optMale.AutoSize = true;
            optMale.Location = new Point(164, 165);
            optMale.Name = "optMale";
            optMale.Size = new Size(51, 19);
            optMale.TabIndex = 4;
            optMale.TabStop = true;
            optMale.Text = "Nam";
            optMale.UseVisualStyleBackColor = true;
            // 
            // optFemale
            // 
            optFemale.AutoSize = true;
            optFemale.Location = new Point(264, 165);
            optFemale.Name = "optFemale";
            optFemale.Size = new Size(41, 19);
            optFemale.TabIndex = 4;
            optFemale.TabStop = true;
            optFemale.Text = "Nữ";
            optFemale.UseVisualStyleBackColor = true;
            // 
            // txtAverageScore
            // 
            txtAverageScore.Location = new Point(164, 197);
            txtAverageScore.Name = "txtAverageScore";
            txtAverageScore.Size = new Size(100, 23);
            txtAverageScore.TabIndex = 0;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(164, 278);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Thêm/Sửa";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(245, 278);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // cmbFaculty
            // 
            cmbFaculty.FormattingEnabled = true;
            cmbFaculty.Location = new Point(164, 235);
            cmbFaculty.Name = "cmbFaculty";
            cmbFaculty.Size = new Size(121, 23);
            cmbFaculty.TabIndex = 7;
            // 
            // dgvStudent
            // 
            dgvStudent.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudent.Location = new Point(348, 95);
            dgvStudent.Name = "dgvStudent";
            dgvStudent.Size = new Size(534, 238);
            dgvStudent.TabIndex = 8;
            dgvStudent.CellContentClick += dgvStudent_CellContentClick;
            // 
            // lblMaleCount
            // 
            lblMaleCount.AutoSize = true;
            lblMaleCount.Location = new Point(711, 336);
            lblMaleCount.Name = "lblMaleCount";
            lblMaleCount.Size = new Size(116, 15);
            lblMaleCount.TabIndex = 9;
            lblMaleCount.Text = "Tổng Sinh Viên Nam";
            lblMaleCount.Click += lblMaleCount_Click;
            // 
            // lblFemaleCount
            // 
            lblFemaleCount.AutoSize = true;
            lblFemaleCount.Location = new Point(833, 336);
            lblFemaleCount.Name = "lblFemaleCount";
            lblFemaleCount.Size = new Size(23, 15);
            lblFemaleCount.TabIndex = 9;
            lblFemaleCount.Text = "Nữ";
            lblFemaleCount.Click += lblMaleCount_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(894, 450);
            Controls.Add(lblFemaleCount);
            Controls.Add(lblMaleCount);
            Controls.Add(dgvStudent);
            Controls.Add(cmbFaculty);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(optFemale);
            Controls.Add(optMale);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label8);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtAverageScore);
            Controls.Add(txtFullName);
            Controls.Add(txtStudentID);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudent).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtStudentID;
        private TextBox txtFullName;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private RadioButton optMale;
        private RadioButton optFemale;
        private TextBox txtAverageScore;
        private Button btnUpdate;
        private Button btnDelete;
        private ComboBox cmbFaculty;
        private DataGridView dgvStudent;
        private Label lblMaleCount;
        private Label lblFemaleCount;
    }
}
