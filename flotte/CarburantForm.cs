namespace flotte
{
    public partial class CarburantForm : Form
    {
        private readonly FleetContext _context = new FleetContext();

        public CarburantForm()
        {
            InitializeComponent();
        }

        private void CarburantForm_Load(object? sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }
            FormHelper.LoadVehicleComboBox(_context, cmbVehicle);
            LoadCarburants();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosed(e);
        }

        // Charge la collection List<Carburant> depuis la base de données
        private void LoadCarburants()
        {
            List<Carburant> liste = _context.Carburants.ToList();
            liste.Reverse();
            carburantGrid.DataSource = liste;
        }

        // Retourne l'enregistrement sélectionné dans le tableau (ou null)
        private Carburant? GetSelected()
        {
            if (carburantGrid.CurrentRow == null)
            {
                return null;
            }
            return carburantGrid.CurrentRow.DataBoundItem as Carburant;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            Carburant carburant = new Carburant();
            if (!FillFromInputs(carburant))
            {
                return;
            }

            _context.Carburants.Add(carburant);
            if (FormHelper.Save(_context))
            {
                LoadCarburants();
                ClearFields();
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            Carburant? selected = GetSelected();
            if (selected == null)
            {
                FormHelper.Warn("Sélectionnez un plein à modifier.");
                return;
            }

            Carburant? carburant = _context.Carburants.Find(selected.Id);
            if (carburant == null)
            {
                return;
            }
            if (!FillFromInputs(carburant))
            {
                return;
            }

            if (FormHelper.Save(_context))
            {
                LoadCarburants();
                ClearFields();
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            Carburant? selected = GetSelected();
            if (selected == null)
            {
                FormHelper.Warn("Sélectionnez un plein à supprimer.");
                return;
            }
            if (!FormHelper.Confirm("Supprimer cet enregistrement de carburant ?"))
            {
                return;
            }

            Carburant? carburant = _context.Carburants.Find(selected.Id);
            if (carburant == null)
            {
                return;
            }

            _context.Carburants.Remove(carburant);
            if (FormHelper.Save(_context))
            {
                LoadCarburants();
                ClearFields();
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        // Remplit les zones de saisie quand on clique sur une ligne
        private void carburantGrid_SelectionChanged(object? sender, EventArgs e)
        {
            Carburant? carburant = GetSelected();
            if (carburant == null)
            {
                return;
            }

            FormHelper.SelectVehicle(cmbVehicle, carburant.VehicleId);
            FormHelper.SetSafeDate(dtpDate, carburant.Date);
            txtLiters.Text = carburant.Liters.ToString();
            txtPrix.Text = carburant.PrixParLiter.ToString();
            txtKm.Text = carburant.Kilometrage.ToString();
        }

        // Valide la saisie et remplit l'objet Carburant
        private bool FillFromInputs(Carburant carburant)
        {
            Vehicle? vehicle = cmbVehicle.SelectedItem as Vehicle;
            if (vehicle == null)
            {
                FormHelper.Warn("Sélectionnez un véhicule.");
                return false;
            }

            float liters;
            if (!float.TryParse(txtLiters.Text, out liters) || liters <= 0)
            {
                FormHelper.Warn("Le nombre de litres doit être un nombre positif.");
                return false;
            }

            float prix;
            if (!float.TryParse(txtPrix.Text, out prix) || prix <= 0)
            {
                FormHelper.Warn("Le prix par litre doit être un nombre positif.");
                return false;
            }

            float km;
            if (!float.TryParse(txtKm.Text, out km))
            {
                FormHelper.Warn("Le kilométrage doit être un nombre valide.");
                return false;
            }

            carburant.VehicleId = vehicle.Id;
            carburant.Date = dtpDate.Value;
            carburant.Liters = liters;
            carburant.PrixParLiter = prix;
            carburant.Kilometrage = km;
            return true;
        }

        private void ClearFields()
        {
            if (cmbVehicle.Items.Count > 0)
            {
                cmbVehicle.SelectedIndex = 0;
            }
            dtpDate.Value = DateTime.Today;
            txtLiters.Clear();
            txtPrix.Clear();
            txtKm.Clear();
        }
    }
}
