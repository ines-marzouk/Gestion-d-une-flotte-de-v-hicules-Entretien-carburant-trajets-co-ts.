using Microsoft.EntityFrameworkCore;

namespace flotte
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            try
            {
                using (FleetContext context = new FleetContext())
                {
                    context.Database.Migrate();
                }
                RefreshStats();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de l'initialisation de la base de données :\n" + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Calcule les statistiques avec des collections List<T> et l'interface ICout (comme dans le cours)
        private void RefreshStats()
        {
            using (FleetContext context = new FleetContext())
            {
                List<Vehicle> vehicles = context.Vehicles.ToList();
                List<User> users = context.Users.ToList();
                List<Voyages> voyages = context.Voyages.ToList();
                List<Carburant> carburants = context.Carburants.ToList();
                List<Maintenance> maintenances = context.Maintenances.ToList();

                // Liste hétérogène regroupant toutes les opérations (classe mère OperationVehicule)
                List<OperationVehicule> operations = new List<OperationVehicule>();
                operations.AddRange(voyages);
                operations.AddRange(carburants);
                operations.AddRange(maintenances);

                // On additionne uniquement les opérations qui implémentent l'interface ICout
                float coutTotal = 0;
                foreach (OperationVehicule op in operations)
                {
                    if (op is ICout depense)
                    {
                        coutTotal += depense.CalculerCout();
                    }
                }

                lblStatVehicles.Text = "Véhicules : " + vehicles.Count;
                lblStatUsers.Text = "Conducteurs : " + users.Count;
                lblStatVoyages.Text = "Trajets : " + voyages.Count;
                lblStatTotalCost.Text = "Coût total : " + coutTotal.ToString("N2") + " DT";
            }
        }

        private void OpenForm(Form form)
        {
            using (form)
            {
                form.ShowDialog(this);
            }
            RefreshStats();
        }

        private void btnVehicles_Click(object? sender, EventArgs e)
        {
            OpenForm(new VehiclesForm());
        }

        private void btnUsers_Click(object? sender, EventArgs e)
        {
            OpenForm(new UsersForm());
        }

        private void btnVoyages_Click(object? sender, EventArgs e)
        {
            OpenForm(new VoyagesForm());
        }

        private void btnCarburant_Click(object? sender, EventArgs e)
        {
            OpenForm(new CarburantForm());
        }

        private void btnMaintenance_Click(object? sender, EventArgs e)
        {
            OpenForm(new MaintenanceForm());
        }

        private void btnDirections_Click(object? sender, EventArgs e)
        {
            OpenForm(new DirectionsForm());
        }
    }
}
