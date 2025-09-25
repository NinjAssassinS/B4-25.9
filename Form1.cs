namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbFaculty.Items.Add("QTKD");
            cmbFaculty.Items.Add("CNTT");
            cmbFaculty.Items.Add("NNA");
            cmbFaculty.SelectedIndex = 0;

            optFemale.Checked = true;

            dgvStudent.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvStudent.ColumnCount = 5;
            dgvStudent.Columns[0].Name = "MSSV";
            dgvStudent.Columns[1].Name = "Họ Tên";
            dgvStudent.Columns[2].Name = "Giới Tính";
            dgvStudent.Columns[3].Name = "Điểm TB";
            dgvStudent.Columns[4].Name = "Khoa";

            UpdateGenderCount();
        }
        private int GetSelectedRow(string studentID)
        {
            for (int i = 0; i < dgvStudent.Rows.Count; i++)
            {
                if (dgvStudent.Rows[i].Cells[0].Value != null &&
    dgvStudent.Rows[i].Cells[0].Value.ToString() == studentID)
                {
                    return i;
                }
            }
            return -1;
        }

        private void InsertUpdate(int selectedRow)
        {
            dgvStudent.Rows[selectedRow].Cells[0].Value = txtStudentID.Text;
            dgvStudent.Rows[selectedRow].Cells[1].Value = txtFullName.Text;
            dgvStudent.Rows[selectedRow].Cells[2].Value = optFemale.Checked ? "Nữ" : "Nam";
            dgvStudent.Rows[selectedRow].Cells[3].Value = float.Parse(txtAverageScore.Text).ToString();
            dgvStudent.Rows[selectedRow].Cells[4].Value = cmbFaculty.Text;
        }

        private void UpdateGenderCount()
        {
            int male = 0, female = 0;
            foreach (DataGridViewRow row in dgvStudent.Rows)
            {
                if (row.Cells[2].Value != null)
                {
                    string gender = row.Cells[2].Value.ToString();
                    if (gender == "Nam") male++;
                    else if (gender == "Nữ") female++;
                }
            }
            lblMaleCount.Text = $"Nam: {male}";
            lblFemaleCount.Text = $"Nữ: {female}";
        }


        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void txtFullName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtStudentID_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblMaleCount_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtStudentID.Text) ||
                    string.IsNullOrWhiteSpace(txtFullName.Text) ||
                    string.IsNullOrWhiteSpace(txtAverageScore.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo");
                    return;
                }

                int row = GetSelectedRow(txtStudentID.Text);

                if (row == -1) // Thêm mới
                {
                    dgvStudent.Rows.Add(
                        txtStudentID.Text,
                        txtFullName.Text,
                        optFemale.Checked ? "Nữ" : "Nam",
                        float.Parse(txtAverageScore.Text).ToString(),
                        cmbFaculty.Text
                    );
                    MessageBox.Show("Thêm mới dữ liệu thành công!");
                }
                else // Cập nhật
                {
                    InsertUpdate(row);
                    MessageBox.Show("Cập nhật dữ liệu thành công!");
                }

                UpdateGenderCount(); // Cập nhật đếm nam/nữ
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                string studentID = txtStudentID.Text;
                int row = GetSelectedRow(studentID);

                if (row == -1)
                {
                    MessageBox.Show("Không tìm thấy MSSV cần xóa!", "Lỗi");
                    return;
                }

                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    dgvStudent.Rows.RemoveAt(row);
                    MessageBox.Show("Xóa sinh viên thành công!");
                    UpdateGenderCount();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void dgvStudent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvStudent_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStudent.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvStudent.SelectedRows[0];

                txtStudentID.Text = row.Cells[0].Value.ToString();
                txtFullName.Text = row.Cells[1].Value.ToString();
                string gender = row.Cells[2].Value.ToString();
                if (gender == "Nam") optMale.Checked = true;
                else optFemale.Checked = true;

                txtAverageScore.Text = row.Cells[3].Value.ToString();
                cmbFaculty.Text = row.Cells[4].Value.ToString();
            }
        }
    }
}
