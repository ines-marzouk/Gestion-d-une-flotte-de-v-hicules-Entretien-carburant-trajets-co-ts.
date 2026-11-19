using Microsoft.EntityFrameworkCore;

namespace flotte
{
    public partial class Form1 : Form
    {
        private readonly FleetContext _context = new();

        public Form1()
        {
            InitializeComponent();
            FormClosed += (_, _) => _context.Dispose();
            _context.Database.Migrate();
            LoadVehicles();
        }

        private void LoadVehicles()
        {
            vehicleGrid.DataSource = _context.Vehicles
                .AsNoTracking()
                .OrderBy(v => v.Id)
                .ToList();
        }

        private void AddVehicle_Click(object? sender, EventArgs e)
        {
            if (!TryReadVehicle(out var vehicle))
            {
                return;
            }

            _context.Vehicles.Add(vehicle);
            _context.SaveChanges();
            LoadVehicles();
            ClearInputs();
        }

        private void UpdateVehicle_Click(object? sender, EventArgs e)
        {
            if (vehicleGrid.CurrentRow?.DataBoundItem is not Vehicle selectedVehicle)
            {
                MessageBox.Show("Sélectionnez un véhicule à modifier.", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryReadVehicle(out var vehicle))
            {
                return;
            }

            var storedVehicle = _context.Vehicles.Find(selectedVehicle.Id);
            if (storedVehicle is null)
            {
                return;
            }

            storedVehicle.Matricule = vehicle.Matricule;
            storedVehicle.Marque = vehicle.Marque;
            storedVehicle.Modele = vehicle.Modele;
            storedVehicle.Kilométrage = vehicle.Kilométrage;
            storedVehicle.NextServiceKm = vehicle.NextServiceKm;

            try
            {
                _context.SaveChanges();
                LoadVehicles();
                ClearInputs();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Impossible de modifier le véhicule : {ex.InnerException?.Message ?? ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteVehicle_Click(object? sender, EventArgs e)
        {
            if (vehicleGrid.CurrentRow?.DataBoundItem is not Vehicle selectedVehicle)
            {
                MessageBox.Show("Sélectionnez un véhicule à supprimer.", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmation = MessageBox.Show(
                $"Supprimer le véhicule {selectedVehicle.Matricule} ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            _context.Vehicles.Remove(_context.Vehicles.Find(selectedVehicle.Id)!);
            _context.SaveChanges();
            LoadVehicles();
            ClearInputs();
        }

        private bool TryReadVehicle(out Vehicle vehicle)
        {
            vehicle = new Vehicle();

            if (string.IsNullOrWhiteSpace(matriculeText.Text) ||
                string.IsNullOrWhiteSpace(marqueText.Text) ||
                string.IsNullOrWhiteSpace(modeleText.Text))
            {
                MessageBox.Show("La matricule, la marque et le modèle sont obligatoires.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!double.TryParse(kilometrageText.Text, out var kilometrage) ||
                !double.TryParse(nextServiceText.Text, out var nextServiceKm))
            {
                MessageBox.Show("Le kilométrage doit être numérique.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            vehicle.Matricule = matriculeText.Text.Trim();
            vehicle.Marque = marqueText.Text.Trim();
            vehicle.Modele = modeleText.Text.Trim();
            vehicle.Kilométrage = kilometrage;
            vehicle.NextServiceKm = nextServiceKm;
            return true;
        }

        private void VehicleGrid_SelectionChanged(object? sender, EventArgs e)
        {
            if (vehicleGrid.CurrentRow?.DataBoundItem is not Vehicle vehicle)
            {
                return;
            }

            matriculeText.Text = vehicle.Matricule;
            marqueText.Text = vehicle.Marque;
            modeleText.Text = vehicle.Modele;
            kilometrageText.Text = vehicle.Kilométrage.ToString();
            nextServiceText.Text = vehicle.NextServiceKm.ToString();
        }

        private void ClearInputs()
        {
            matriculeText.Clear();
            marqueText.Clear();
            modeleText.Clear();
            kilometrageText.Clear();
            nextServiceText.Clear();
        }

    }
}
