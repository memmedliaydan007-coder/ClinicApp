using System;
using System.Windows.Forms;
using ClinicApp.Data;

namespace ClinicApp.UI
{
    public partial class Form1 : Form
    {
        private readonly IDoctorRepository _repository;
        private int _selectedDoctorId = 0;

        public Form1()
        {
            InitializeComponent();
            _repository = new DoctorRepository();

        
            LoadSpecialties();
            LoadDoctors();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadSpecialties();
            LoadDoctors();
        }

        private void LoadSpecialties()
        {
            cmbSpecialty.DataSource = _repository.GetSpecialties();
            cmbSpecialty.DisplayMember = "Name";
            cmbSpecialty.ValueMember = "SpecialtyId";
        }

        private void LoadDoctors()
        {
            dgvDoctors.DataSource = _repository.GetAll();

            // ID sütunlarını gizlədib başlıqları səliqəyə salırıq
            if (dgvDoctors.Columns["DoctorId"] != null) dgvDoctors.Columns["DoctorId"].Visible = false;
            if (dgvDoctors.Columns["SpecialtyId"] != null) dgvDoctors.Columns["SpecialtyId"].Visible = false;

            if (dgvDoctors.Columns["FullName"] != null) dgvDoctors.Columns["FullName"].HeaderText = "Ad Soyad";
            if (dgvDoctors.Columns["Fee"] != null) dgvDoctors.Columns["Fee"].HeaderText = "Qonorar";
            if (dgvDoctors.Columns["Experience"] != null) dgvDoctors.Columns["Experience"].HeaderText = "Təcrübə (il)";
            if (dgvDoctors.Columns["SpecialtyName"] != null) dgvDoctors.Columns["SpecialtyName"].HeaderText = "İxtisas";
        }

        private bool ValidateInputs(out decimal fee, out int experience)
        {
            fee = 0;
            experience = 0;

            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtFee.Text) ||
                string.IsNullOrWhiteSpace(txtExperience.Text))
            {
                MessageBox.Show("Bütün sahələri doldurun!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtFee.Text, out fee) || fee <= 0)
            {
                MessageBox.Show("Qonorar 0-dan böyük düzgün ədəd olmalıdır!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtExperience.Text, out experience) || experience < 0)
            {
                MessageBox.Show("Təcrübə mənfi olmayan tam ədəd olmalıdır!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            txtFullName.Clear();
            txtFee.Clear();
            txtExperience.Clear();
            _selectedDoctorId = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out decimal fee, out int experience)) return;

            var doctor = new Doctor
            {
                FullName = txtFullName.Text.Trim(),
                Fee = fee,
                Experience = experience,
                SpecialtyId = (int)cmbSpecialty.SelectedValue
            };

            _repository.Add(doctor);
            LoadDoctors();
            ClearInputs();
            MessageBox.Show("Həkim uğurla əlavə edildi.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvDoctors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvDoctors.Rows[e.RowIndex];
                _selectedDoctorId = Convert.ToInt32(row.Cells["DoctorId"].Value);
                txtFullName.Text = row.Cells["FullName"].Value.ToString();
                txtFee.Text = row.Cells["Fee"].Value.ToString();
                txtExperience.Text = row.Cells["Experience"].Value.ToString();
                cmbSpecialty.SelectedValue = Convert.ToInt32(row.Cells["SpecialtyId"].Value);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedDoctorId == 0)
            {
                MessageBox.Show("Yeniləmək üçün siyahıdan həkim seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs(out decimal fee, out int experience)) return;

            var doctor = new Doctor
            {
                DoctorId = _selectedDoctorId,
                FullName = txtFullName.Text.Trim(),
                Fee = fee,
                Experience = experience
            };

            _repository.Update(doctor);
            LoadDoctors();
            ClearInputs();
            MessageBox.Show("Həkim məlumatları yeniləndi.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedDoctorId == 0)
            {
                MessageBox.Show("Silmək üçün siyahıdan həkim seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Seçilmiş həkimi silmək istədiyinizə əminsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                _repository.Delete(_selectedDoctorId);
                LoadDoctors();
                ClearInputs();
                MessageBox.Show("Həkim silindi.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dgvDoctors_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}