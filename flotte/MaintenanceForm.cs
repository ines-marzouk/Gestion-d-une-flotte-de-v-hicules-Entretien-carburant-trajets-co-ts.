namespace flotte
{
    public partial class MaintenanceForm : Form
    {
        private readonly FleetContext _context = new FleetContext();

        public MaintenanceForm()
        {
            InitializeComponent();
        }

        private void MaintenanceForm_Load(object? sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }
            FormHelper.LoadVehicleComboBox(_context, cmbVehicle);
            LoadMaintenances();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosed(e);
        }

        // Charge la collection List<Maintenance> depuis la base de données
        private void LoadMaintenances()
        {
            List<Maintenance> liste = _context.Maintenances.ToList();
            liste.Reverse();
            maintenanceGrid.DataSource = liste;
        }

        // Retourne l'entretien sélectionné dans le tableau (ou null)
        private Maintenance? GetSelected()
        {
            if (maintenanceGrid.CurrentRow == null)
            {
                return null;
            }
            return maintenanceGrid.CurrentRow.DataBoundItem as Maintenance;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            Maintenance maintenance = new Maintenance();
            if (!FillFromInputs(maintenance))
            {
                return;
            }

            _context.Maintenances.Add(maintenance);
            if (FormHelper.Save(_context))
            {
                LoadMaintenances();
                ClearFields();
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            Maintenance? selected = GetSelected();
            if (selected == null)
            {
                FormHelper.Warn("Sélectionnez un entretien à modifier.");
                return;
            }

            Maintenance? maintenance = _context.Maintenances.Find(selected.Id);
            if (maintenance == null)
            {
                return;
            }
            if (!FillFromInputs(maintenance))
            {
                return;
            }

            if (FormHelper.Save(_context))
            {
                LoadMaintenances();
                ClearFields();
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            Maintenance? selected = GetSelected();
            if (selected == null)
            {
                FormHelper.Warn("Sélectionnez un entretien à supprimer.");
                return;
            }
            if (!FormHelper.Confirm("Supprimer cet entretien ?"))
            {
                return;
            }

            Maintenance? maintenance = _context.Maintenances.Find(selected.Id);
            if (maintenance == null)
            {
                return;
            }

            _context.Maintenances.Remove(maintenance);
            if (FormHelper.Save(_context))
            {
                LoadMaintenances();
                ClearFields();
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        // Remplit les zones de saisie quand on clique sur une ligne
        private void maintenanceGrid_SelectionChanged(object? sender, EventArgs e)
        {
            Maintenance? maintenance = GetSelected();
            if (maintenance == null)
            {
                return;
            }

            FormHelper.SelectVehicle(cmbVehicle, maintenance.VehicleId);
            FormHelper.SetSafeDate(dtpDate, maintenance.Date);
            txtType.Text = maintenance.Type;
            txtPrix.Text = maintenance.Prix.ToString();
            txtKm.Text = maintenance.Kilométrage.ToString();
            txtNotes.Text = maintenance.Notes;
        }

        // Valide la saisie et remplit l'objet Maintenance
        private bool FillFromInputs(Maintenance maintenance)
        {
            Vehicle? vehicle = cmbVehicle.SelectedItem as Vehicle;
            if (vehicle == null)
            {
                FormHelper.Warn("Sélectionnez un véhicule.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtType.Text))
            {
                FormHelper.Warn("Le type d'entretien est obligatoire.");
                return false;
            }

            float prix;
            if (!float.TryParse(txtPrix.Text, out prix) || prix < 0)
            {
                FormHelper.Warn("Le prix doit être un nombre valide.");
                return false;
            }

            float km;
            if (!float.TryParse(txtKm.Text, out km))
            {
                FormHelper.Warn("Le kilométrage doit être un nombre valide.");
                return false;
            }

            maintenance.VehicleId = vehicle.Id;
            maintenance.Date = dtpDate.Value;
            maintenance.Type = txtType.Text.Trim();
            maintenance.Prix = prix;
            maintenance.Kilométrage = km;
            maintenance.Notes = txtNotes.Text.Trim();
            return true;
        }

        private void ClearFields()
        {
            if (cmbVehicle.Items.Count > 0)
            {
                cmbVehicle.SelectedIndex = 0;
            }
            dtpDate.Value = DateTime.Today;
            txtType.Clear();
            txtPrix.Clear();
            txtKm.Clear();
            txtNotes.Clear();
        }
    }
}
