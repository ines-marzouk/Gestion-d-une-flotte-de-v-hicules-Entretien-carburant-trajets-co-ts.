namespace flotte
{
    public partial class VoyagesForm : Form
    {
        private readonly FleetContext _context = new FleetContext();

        public VoyagesForm()
        {
            InitializeComponent();
        }

        private void VoyagesForm_Load(object? sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }
            FormHelper.LoadVehicleComboBox(_context, cmbVehicle);
            LoadVoyages();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosed(e);
        }

        // Charge la collection List<Voyages> depuis la base de données
        private void LoadVoyages()
        {
            List<Voyages> liste = _context.Voyages.ToList();
            liste.Reverse();
            voyageGrid.DataSource = liste;
        }

        // Retourne le trajet sélectionné dans le tableau (ou null)
        private Voyages? GetSelected()
        {
            if (voyageGrid.CurrentRow == null)
            {
                return null;
            }
            return voyageGrid.CurrentRow.DataBoundItem as Voyages;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            Voyages voyage = new Voyages();
            if (!FillFromInputs(voyage))
            {
                return;
            }

            _context.Voyages.Add(voyage);
            if (FormHelper.Save(_context))
            {
                LoadVoyages();
                ClearFields();
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            Voyages? selected = GetSelected();
            if (selected == null)
            {
                FormHelper.Warn("Sélectionnez un trajet à modifier.");
                return;
            }

            Voyages? voyage = _context.Voyages.Find(selected.Id);
            if (voyage == null)
            {
                return;
            }
            if (!FillFromInputs(voyage))
            {
                return;
            }

            if (FormHelper.Save(_context))
            {
                LoadVoyages();
                ClearFields();
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            Voyages? selected = GetSelected();
            if (selected == null)
            {
                FormHelper.Warn("Sélectionnez un trajet à supprimer.");
                return;
            }
            if (!FormHelper.Confirm("Supprimer ce trajet ?"))
            {
                return;
            }

            Voyages? voyage = _context.Voyages.Find(selected.Id);
            if (voyage == null)
            {
                return;
            }

            _context.Voyages.Remove(voyage);
            if (FormHelper.Save(_context))
            {
                LoadVoyages();
                ClearFields();
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        // Remplit les zones de saisie quand on clique sur une ligne
        private void voyageGrid_SelectionChanged(object? sender, EventArgs e)
        {
            Voyages? voyage = GetSelected();
            if (voyage == null)
            {
                return;
            }

            FormHelper.SelectVehicle(cmbVehicle, voyage.VehicleId);
            txtDriver.Text = voyage.Driver;
            FormHelper.SetSafeDate(dtpDate, voyage.Date);
            txtOrigin.Text = voyage.Origin;
            txtDest.Text = voyage.Destination;
            txtStartKm.Text = voyage.StartKm.ToString();
            txtEndKm.Text = voyage.EndKm.ToString();
        }

        // Valide la saisie et remplit l'objet Voyages
        private bool FillFromInputs(Voyages voyage)
        {
            Vehicle? vehicle = cmbVehicle.SelectedItem as Vehicle;
            if (vehicle == null)
            {
                FormHelper.Warn("Sélectionnez un véhicule.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtOrigin.Text) || string.IsNullOrWhiteSpace(txtDest.Text))
            {
                FormHelper.Warn("Le lieu de départ et d'arrivée sont obligatoires.");
                return false;
            }

            float startKm;
            float endKm;
            if (!float.TryParse(txtStartKm.Text, out startKm) ||
                !float.TryParse(txtEndKm.Text, out endKm))
            {
                FormHelper.Warn("Les kilométrages doivent être des nombres valides.");
                return false;
            }
            if (endKm < startKm)
            {
                FormHelper.Warn("Le km arrivée doit être supérieur ou égal au km départ.");
                return false;
            }

            voyage.VehicleId = vehicle.Id;
            voyage.Driver = txtDriver.Text.Trim();
            voyage.Date = dtpDate.Value;
            voyage.Origin = txtOrigin.Text.Trim();
            voyage.Destination = txtDest.Text.Trim();
            voyage.StartKm = startKm;
            voyage.EndKm = endKm;
            return true;
        }

        private void ClearFields()
        {
            if (cmbVehicle.Items.Count > 0)
            {
                cmbVehicle.SelectedIndex = 0;
            }
            txtDriver.Clear();
            dtpDate.Value = DateTime.Today;
            txtOrigin.Clear();
            txtDest.Clear();
            txtStartKm.Clear();
            txtEndKm.Clear();
        }
    }
}
