namespace flotte
{
    public partial class DirectionsForm : Form
    {
        private readonly FleetContext _context = new FleetContext();

        public DirectionsForm()
        {
            InitializeComponent();
        }

        private void DirectionsForm_Load(object? sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }
            LoadDirections();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosed(e);
        }

        // Charge la collection List<Direction> depuis la base de données
        private void LoadDirections()
        {
            List<Direction> liste = _context.Directions.ToList();
            directionGrid.DataSource = liste;
        }

        // Retourne la direction sélectionnée dans le tableau (ou null)
        private Direction? GetSelected()
        {
            if (directionGrid.CurrentRow == null)
            {
                return null;
            }
            return directionGrid.CurrentRow.DataBoundItem as Direction;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            Direction direction = new Direction();
            if (!FillFromInputs(direction))
            {
                return;
            }

            _context.Directions.Add(direction);
            if (FormHelper.Save(_context))
            {
                LoadDirections();
                ClearFields();
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            Direction? selected = GetSelected();
            if (selected == null)
            {
                FormHelper.Warn("Sélectionnez une direction à modifier.");
                return;
            }

            Direction? direction = _context.Directions.Find(selected.Id);
            if (direction == null)
            {
                return;
            }
            if (!FillFromInputs(direction))
            {
                return;
            }

            if (FormHelper.Save(_context))
            {
                LoadDirections();
                ClearFields();
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            Direction? selected = GetSelected();
            if (selected == null)
            {
                FormHelper.Warn("Sélectionnez une direction à supprimer.");
                return;
            }
            if (!FormHelper.Confirm("Supprimer la direction " + selected.Nom + " ?"))
            {
                return;
            }

            Direction? direction = _context.Directions.Find(selected.Id);
            if (direction == null)
            {
                return;
            }

            _context.Directions.Remove(direction);
            if (FormHelper.Save(_context))
            {
                LoadDirections();
                ClearFields();
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        // Remplit les zones de saisie quand on clique sur une ligne
        private void directionGrid_SelectionChanged(object? sender, EventArgs e)
        {
            Direction? direction = GetSelected();
            if (direction == null)
            {
                return;
            }

            txtNom.Text = direction.Nom;
            txtManager.Text = direction.Manager;
            txtEmail.Text = direction.Email;
            txtTel.Text = direction.Telephone;
            txtAddr.Text = direction.Address;
        }

        // Valide la saisie et remplit l'objet Direction
        private bool FillFromInputs(Direction direction)
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                FormHelper.Warn("Le nom de la direction est obligatoire.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                FormHelper.Warn("L'email de la direction est obligatoire.");
                return false;
            }

            direction.Nom = txtNom.Text.Trim();
            direction.Manager = txtManager.Text.Trim();
            direction.Email = txtEmail.Text.Trim();
            direction.Telephone = txtTel.Text.Trim();
            direction.Address = txtAddr.Text.Trim();
            return true;
        }

        private void ClearFields()
        {
            txtNom.Clear();
            txtManager.Clear();
            txtEmail.Clear();
            txtTel.Clear();
            txtAddr.Clear();
        }
    }
}
