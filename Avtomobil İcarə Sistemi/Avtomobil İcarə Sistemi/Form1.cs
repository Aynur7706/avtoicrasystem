using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace Avtomobil_İcarə_Sistemi
{
    public partial class Form1 : Form
    {
        string carsPath = "Cars.txt"; // Avtomobil markaları
        DataTable rentalTable = new DataTable();

        public Form1()
        {
            InitializeComponent();
            InitializeData();
        }

        private void InitializeData()
        {
            // ComboBox üçün avtomobilləri fayldan yüklə
            if (!File.Exists(carsPath))
                File.WriteAllLines(carsPath, new string[] { "BMW", "Mercedes", "Toyota" });

            var cars = File.ReadAllLines(carsPath);
            cmbCars.DataSource = cars.ToList();

            // DataGridView sütunları
            rentalTable.Columns.Add("Avtomobil");
            rentalTable.Columns.Add("Başlanğıc");
            rentalTable.Columns.Add("Bitiş");
            rentalTable.Columns.Add("Günlük qiymət");
            rentalTable.Columns.Add("Əlavələr");
            rentalTable.Columns.Add("Cəmi qiymət");

            dgvData.DataSource = rentalTable;
        }

        // ===== Hesabla =====
        private void btnCalc_Click(object sender, EventArgs e)
        {
            if (cmbCars.SelectedIndex < 0)
            {
                MessageBox.Show("Avtomobil seçin!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string car = cmbCars.SelectedItem.ToString();
            DateTime start = dtStart.Value.Date;
            DateTime end = dtEnd.Value.Date;
            if (end < start)
            {
                MessageBox.Show("Bitiş tarixi başlanğıc tarixindən kiçik ola bilməz!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int days = (end - start).Days + 1; // daxil olmaqla
            decimal price = numPrice.Value;
            decimal extra = 0;

            List<string> extrasList = new List<string>();
            if (chkInsurance.Checked) { extra += 10; extrasList.Add("Sığorta"); }
            if (chkGPS.Checked) { extra += 5; extrasList.Add("GPS"); }
            if (chkChildSeat.Checked) { extra += 3; extrasList.Add("Uşaq oturacağı"); }

            decimal total = days * (price + extra);
            string extras = extrasList.Count > 0 ? string.Join(", ", extrasList) : "Yoxdur";

            lblResult.Text = $"Ümumi qiymət: {total} AZN";

            rentalTable.Rows.Add(car, start.ToShortDateString(), end.ToShortDateString(), price, extras, total);
        }

        // ===== Sıfırla =====
        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbCars.SelectedIndex = 0;
            dtStart.Value = DateTime.Now;
            dtEnd.Value = DateTime.Now;
            numPrice.Value = 50;
            chkInsurance.Checked = false;
            chkGPS.Checked = false;
            chkChildSeat.Checked = false;
            lblResult.Text = "";
        }

        // ===== Saxla (JSON) =====
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (rentalTable.Rows.Count == 0)
            {
                MessageBox.Show("Saxlanacaq məlumat yoxdur!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // DataTable-dan JSON formatına çevir
            var list = new List<Dictionary<string, string>>();
            foreach (DataRow row in rentalTable.Rows)
            {
                var dict = new Dictionary<string, string>();
                foreach (DataColumn col in rentalTable.Columns)
                    dict[col.ColumnName] = row[col].ToString();
                list.Add(dict);
            }

            try
            {
                // Faylı avtomatik masaüstünə saxla
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string filePath = Path.Combine(desktopPath, "icare.json");

                File.WriteAllText(filePath, JsonConvert.SerializeObject(list, Formatting.Indented));
                MessageBox.Show($"Məlumatlar uğurla saxlanıldı!\n{filePath}", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Faylı yazmaq mümkün olmadı:\n" + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===== Aç (JSON) =====
        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "JSON faylları|*.json";
            ofd.Title = "JSON faylını aç";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string json = File.ReadAllText(ofd.FileName);

                if (string.IsNullOrWhiteSpace(json))
                {
                    MessageBox.Show("Fayl boşdur!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    var list = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(json);
                    rentalTable.Rows.Clear();

                    foreach (var dict in list)
                    {
                        rentalTable.Rows.Add(
                            dict.ContainsKey("Avtomobil") ? dict["Avtomobil"] : "",
                            dict.ContainsKey("Başlanğıc") ? dict["Başlanğıc"] : "",
                            dict.ContainsKey("Bitiş") ? dict["Bitiş"] : "",
                            dict.ContainsKey("Günlük qiymət") ? dict["Günlük qiymət"] : "",
                            dict.ContainsKey("Əlavələr") ? dict["Əlavələr"] : "",
                            dict.ContainsKey("Cəmi qiymət") ? dict["Cəmi qiymət"] : ""
                        );
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Faylı oxumaqda xəta baş verdi:\n" + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
