using System;
using System.Linq;
using System.Windows.Forms;
using ClinicApp.Data;

namespace ClinicApp.UI
{
    public partial class Form1 : Form
    {
        private readonly string _connStr = "Server=.;Database=ClinicDB;Trusted_Connection=True;TrustServerCertificate=True;";
        private readonly IDoctorRepository _repo;
        private int _selectedDoctorId = 0;

        public Form1()
        {
            InitializeComponent();
            _repo = new DoctorRepository(_connStr);
            LoadSpecialties();
            LoadDoctors();
        }

        private void LoadSpecialties()
        {
            cmbSpecialty.DataSource = _repo.GetSpecialties();
            cmbSpecialty.DisplayMember = "Name";
            cmbSpecialty.ValueMember = "SpecialtyId";
        }

        private void LoadDoctors()
        {
            dgvDoctors.DataSource = _repo.GetAll().Select(d => new
            {
                ID = d.DoctorId,
                Ad = d.FullName,
                Qonorar = d.Fee,
                Təcrübə = d.Experience,
                İxtisas = d.SpecialtyName
            }).ToList();
        }

        private bool ValidateInput(out decimal fee, out int exp)
        {
            fee = 0;
            exp = 0;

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

            if (!int.TryParse(txtExperience.Text, out exp) || exp < 0)
            {
                MessageBox.Show("Təcrübə düzgün tam ədəd olmalıdır!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out decimal fee, out int exp)) return;

            var doctor = new Doctor
            {
                FullName = txtFullName.Text.Trim(),
                Fee = fee,
                Experience = exp,
                SpecialtyId = (int)cmbSpecialty.SelectedValue
            };

            _repo.Add(doctor);
            MessageBox.Show("Həkim uğurla əlavə edildi.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields();
            LoadDoctors();
        }

        private void dgvDoctors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvDoctors.Rows[e.RowIndex];
                _selectedDoctorId = Convert.ToInt32(row.Cells["ID"].Value);
                txtFullName.Text = row.Cells["Ad"].Value.ToString();
                txtFee.Text = row.Cells["Qonorar"].Value.ToString();
                txtExperience.Text = row.Cells["Təcrübə"].Value.ToString();
                cmbSpecialty.Text = row.Cells["İxtisas"].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedDoctorId == 0)
            {
                MessageBox.Show("Yeniləmək üçün siyahıdan həkim seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out decimal fee, out int exp)) return;

            var doctor = new Doctor
            {
                DoctorId = _selectedDoctorId,
                FullName = txtFullName.Text.Trim(),
                Fee = fee,
                Experience = exp
            };

            _repo.Update(doctor);
            MessageBox.Show("Məlumatlar uğurla yeniləndi.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields();
            LoadDoctors();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedDoctorId == 0)
            {
                MessageBox.Show("Silmək üçün siyahıdan həkim seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Bu həkimi silmək istədiyinizə əminsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                _repo.Delete(_selectedDoctorId);
                MessageBox.Show("Həkim silindi.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadDoctors();
            }
        }

        private void ClearFields()
        {
            _selectedDoctorId = 0;
            txtFullName.Clear();
            txtFee.Clear();
            txtExperience.Clear();
        }
    }
}