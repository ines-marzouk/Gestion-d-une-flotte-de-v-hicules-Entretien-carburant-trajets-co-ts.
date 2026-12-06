namespace flotte
{
    public partial class UsersForm : Form
    {
        private readonly FleetContext _context = new FleetContext();

        public UsersForm()
        {
            InitializeComponent();
        }

        private void UsersForm_Load(object? sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }
            LoadUsers();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosed(e);
        }

        // Charge la collection List<User> depuis la base de données
        private void LoadUsers()
        {
            List<User> liste = _context.Users.ToList();
            userGrid.DataSource = liste;
        }

        // Retourne le conducteur sélectionné dans le tableau (ou null)
        private User? GetSelected()
        {
            if (userGrid.CurrentRow == null)
            {
                return null;
            }
            return userGrid.CurrentRow.DataBoundItem as User;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            User user = new User();
            if (!FillFromInputs(user))
            {
                return;
            }

            _context.Users.Add(user);
            if (FormHelper.Save(_context))
            {
                LoadUsers();
                ClearFields();
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            User? selected = GetSelected();
            if (selected == null)
            {
                FormHelper.Warn("Sélectionnez un conducteur à modifier.");
                return;
            }

            User? user = _context.Users.Find(selected.Id);
            if (user == null)
            {
                return;
            }
            if (!FillFromInputs(user))
            {
                return;
            }

            if (FormHelper.Save(_context))
            {
                LoadUsers();
                ClearFields();
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            User? selected = GetSelected();
            if (selected == null)
            {
                FormHelper.Warn("Sélectionnez un conducteur à supprimer.");
                return;
            }
            if (!FormHelper.Confirm("Supprimer " + selected.Nom + " " + selected.Prenom + " ?"))
            {
                return;
            }

            User? user = _context.Users.Find(selected.Id);
            if (user == null)
            {
                return;
            }

            _context.Users.Remove(user);
            if (FormHelper.Save(_context))
            {
                LoadUsers();
                ClearFields();
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        // Remplit les zones de texte quand on clique sur une ligne
        private void userGrid_SelectionChanged(object? sender, EventArgs e)
        {
            User? user = GetSelected();
            if (user == null)
            {
                return;
            }

            txtNom.Text = user.Nom;
            txtPrenom.Text = user.Prenom;
            txtEmail.Text = user.Email;
            txtTel.Text = user.Telephone;
            txtPermis.Text = user.NumPermis;
        }

        // Valide la saisie et remplit l'objet User
        private bool FillFromInputs(User user)
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text) || string.IsNullOrWhiteSpace(txtPrenom.Text))
            {
                FormHelper.Warn("Le nom et le prénom sont obligatoires.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                FormHelper.Warn("L'email est obligatoire.");
                return false;
            }

            user.Nom = txtNom.Text.Trim();
            user.Prenom = txtPrenom.Text.Trim();
            user.Email = txtEmail.Text.Trim();
            user.Telephone = txtTel.Text.Trim();
            user.NumPermis = txtPermis.Text.Trim();
            return true;
        }

        private void ClearFields()
        {
            txtNom.Clear();
            txtPrenom.Clear();
            txtEmail.Clear();
            txtTel.Clear();
            txtPermis.Clear();
        }
    }
}
