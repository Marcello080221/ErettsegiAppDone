using System;
using System.Linq;
using System.Windows;
using System.IO;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace ErettsegiApp
{
    public partial class MainWindow : Window
    {
        private ErettsegiContext db = new ErettsegiContext();

        public MainWindow()
        {
            InitializeComponent();
            db.Database.EnsureCreated(); 
            LoadData();
        }

        private void LoadData()
        {
            dgTantargyak.ItemsSource = db.Tantargyak.ToList();
            lbTetelyek.ItemsSource = db.Tetelyek.ToList();
            UpdateStats();
        }

        private void AddTantargy_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtTantargyNev.Text) && int.TryParse(txtIrasbeliPont.Text, out int pont))
            {
                db.Tantargyak.Add(new Tantargy { Nev = txtTantargyNev.Text, IrasbeliPont = pont });
                db.SaveChanges();
                txtTantargyNev.Clear();
                txtIrasbeliPont.Clear();
                LoadData();
            }
        }

        private void AddTetel_Click(object sender, RoutedEventArgs e)
        {
            if (dgTantargyak.SelectedItem is Tantargy selected && !string.IsNullOrWhiteSpace(txtTetelCim.Text))
            {
                db.Tetelyek.Add(new Tetel
                {
                    TantargyId = selected.Id,
                    Cim = txtTetelCim.Text,
                    Leiras = txtTetelLeiras.Text,
                    Megtanulva = false
                });
                db.SaveChanges();
                txtTetelCim.Clear();
                txtTetelLeiras.Clear();
                LoadData();
            }
            else { MessageBox.Show("Válassz ki egy tantárgyat a listában!"); }
        }

        private void TetelStatusChanged(object sender, RoutedEventArgs e)
        {
            db.SaveChanges(); 
            if (sender is FrameworkElement fe && fe.DataContext is Tetel tetel)
            {
                tetel.MegtanulvaDatuma = tetel.Megtanulva ? DateTime.Now : null;
                db.SaveChanges();
                UpdateStats();
            }
        }

        private void UpdateStats()
        {
            int osszes = db.Tetelyek.Count();
            int kesz = db.Tetelyek.Count(t => t.Megtanulva);
            lblStat.Text = $"Összes tétel: {osszes} | Megtanulva: {kesz} | Hátravan: {osszes - kesz}";
        }

        private void ExportJson_Click(object sender, RoutedEventArgs e)
        {
            var data = db.Tantargyak.Include(t => t.Tetelyek).ToList();
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("erettsegi_mentes.json", json);
            MessageBox.Show("Sikeres exportálás: erettsegi_mentes.json");
        }

        private void DgTantargyak_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (dgTantargyak.SelectedItem is Tantargy s)
            {
                
                int össz = 150;
                string kalk = $"Kalkuláció ({s.Nev}):\n" +
                              $"- 2-eshez: {Math.Max(0, (össz * 0.25) - s.IrasbeliPont)} pont kell szóbelin\n" +
                              $"- 5-öshöz: {Math.Max(0, (össz * 0.80) - s.IrasbeliPont)} pont kell szóbelin";
                MessageBox.Show(kalk, "Szóbeli célkitűzés");
            }
        }
    }
}