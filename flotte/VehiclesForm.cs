namespace flotte
{
    public partial class VehiclesForm : Form
    {
        private readonly FleetContext _context = new FleetContext();

        public VehiclesForm()
        {
            InitializeComponent();
        }

        private void VehiclesForm_Load(object? sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }
            LoadVehicles();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosed(e);
        }

        // Charge la collection List<Vehicle> depuis la base de données dans le tableau
        private void LoadVehicles()
        {
            List<Vehicle> liste = _context.Vehicles.ToList();
            vehicleGrid.DataSource = liste;
        }

        // Retourne le véhicule sélectionné dans le tableau (ou null)
        private Vehicle? GetSelected()
        {
            if (vehicleGrid.CurrentRow == null)
            {
                return null;
            }
            return vehicleGrid.CurrentRow.DataBoundItem as Vehicle;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            Vehicle vehicle = new Vehicle();
            if (!FillFromInputs(vehicle))
            {
                return;
            }

            _context.Vehicles.Add(vehicle);
            if (FormHelper.Save(_context))
            {
                LoadVehicles();
                ClearFields();
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            Vehicle? selected = GetSelected();
            if (selected == null)
            {
                FormHelper.Warn("Sélectionnez un véhicule à modifier.");
                return;
            }

            Vehicle? vehicle = _context.Vehicles.Find(selected.Id);
            if (vehicle == null)
            {
                return;
            }
            if (!FillFromInputs(vehicle))
            {
                return;
            }

            if (FormHelper.Save(_context))
            {
                LoadVehicles();
                ClearFields();
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            Vehicle? selected = GetSelected();
            if (selected == null)
            {
                FormHelper.Warn("Sélectionnez un véhicule à supprimer.");
                return;
            }
            if (!FormHelper.Confirm("Supprimer le véhicule " + selected.Matricule + " ?"))
            {
                return;
            }

            Vehicle? vehicle = _context.Vehicles.Find(selected.Id);
            if (vehicle == null)
            {
                return;
            }

            _context.Vehicles.Remove(vehicle);
            if (FormHelper.Save(_context))
            {
                LoadVehicles();
                ClearFields();
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        // Remplit les zones de texte quand on clique sur une ligne du tableau
        private void vehicleGrid_SelectionChanged(object? sender, EventArgs e)
        {
            Vehicle? vehicle = GetSelected();
            if (vehicle == null)
            {
                return;
            }

            txtMatricule.Text = vehicle.Matricule;
            txtMarque.Text = vehicle.Marque;
            txtModele.Text = vehicle.Modele;
            txtKm.Text = vehicle.Kilométrage.ToString();
            txtNextService.Text = vehicle.NextServiceKm.ToString();
        }

        // Valide la saisie et remplit l'objet Vehicle
        private bool FillFromInputs(Vehicle vehicle)
        {
            if (string.IsNullOrWhiteSpace(txtMatricule.Text) ||
                string.IsNullOrWhiteSpace(txtMarque.Text) ||
                string.IsNullOrWhiteSpace(txtModele.Text))
            {
                FormHelper.Warn("Matricule, marque et modèle sont obligatoires.");
                return false;
            }

            double km;
            double nextService;
            if (!double.TryParse(txtKm.Text, out km) ||
                !double.TryParse(txtNextService.Text, out nextService))
            {
                FormHelper.Warn("Le kilométrage doit être un nombre valide.");
                return false;
            }

            vehicle.Matricule = txtMatricule.Text.Trim();
            vehicle.Marque = txtMarque.Text.Trim();
            vehicle.Modele = txtModele.Text.Trim();
            vehicle.Kilométrage = km;
            vehicle.NextServiceKm = nextService;
            return true;
        }

        private void ClearFields()
        {
            txtMatricule.Clear();
            txtMarque.Clear();
            txtModele.Clear();
            txtKm.Clear();
            txtNextService.Clear();
        }
    }
}
