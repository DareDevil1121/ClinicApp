using System;
using System.Collections.Generic;
using System.Data.SqlClient; // Əgər Microsoft.Data.SqlClient yükləmisinizsə, bunu onunla əvəz edin

namespace ClinicApp.Data
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly string _connectionString;

        public DoctorRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Doctor> GetAll()
        {
            var list = new List<Doctor>();
            string sql = @"SELECT d.DoctorId, d.FullName, d.Fee, d.Experience, d.SpecialtyId, s.Name AS SpecialtyName
                           FROM Doctors d
                           INNER JOIN Specialties s ON d.SpecialtyId = s.SpecialtyId";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Doctor
                        {
                            DoctorId = (int)r["DoctorId"],
                            FullName = r["FullName"].ToString(),
                            Fee = (decimal)r["Fee"],
                            Experience = (int)r["Experience"],
                            SpecialtyId = (int)r["SpecialtyId"],
                            SpecialtyName = r["SpecialtyName"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public void Add(Doctor p)
        {
            string sql = "INSERT INTO Doctors (FullName, Fee, Experience, SpecialtyId) VALUES (@fullName, @fee, @exp, @specId)";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@fullName", p.FullName);
                cmd.Parameters.AddWithValue("@fee", p.Fee);
                cmd.Parameters.AddWithValue("@exp", p.Experience);
                cmd.Parameters.AddWithValue("@specId", p.SpecialtyId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Doctor p)
        {
            string sql = "UPDATE Doctors SET FullName = @fullName, Fee = @fee, Experience = @exp WHERE DoctorId = @id";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@fullName", p.FullName);
                cmd.Parameters.AddWithValue("@fee", p.Fee);
                cmd.Parameters.AddWithValue("@exp", p.Experience);
                cmd.Parameters.AddWithValue("@id", p.DoctorId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            string sql = "DELETE FROM Doctors WHERE DoctorId = @id";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Specialty> GetSpecialties()
        {
            var list = new List<Specialty>();
            string sql = "SELECT SpecialtyId, Name FROM Specialties";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Specialty
                        {
                            SpecialtyId = (int)r["SpecialtyId"],
                            Name = r["Name"].ToString()
                        });
                    }
                }
            }
            return list;
        }
    }
}