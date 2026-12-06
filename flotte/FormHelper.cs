using Microsoft.EntityFrameworkCore;

namespace flotte
{
    /// Classe utilitaire partagée par tous les formulaires.
    internal static class FormHelper
    {
        public static bool Save(FleetContext context)
        {
            try
            {
                context.SaveChanges();
                return true;
            }
            catch (DbUpdateException ex)
            {
                string message = ex.Message;
                if (ex.InnerException != null)
                {
                    message = ex.InnerException.Message;
                }
                MessageBox.Show(message, "Erreur de sauvegarde", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static void Warn(string message)
        {
            MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool Confirm(string message)
        {
            DialogResult result = MessageBox.Show(
                message,
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            return result == DialogResult.Yes;
        }

        // Remplit la liste déroulante avec la collection List<Vehicle>
        public static void LoadVehicleComboBox(FleetContext context, ComboBox comboBox)
        {
            List<Vehicle> vehicles = context.Vehicles.ToList();
            comboBox.DataSource = vehicles;
            comboBox.DisplayMember = "Matricule";
            comboBox.ValueMember = "Id";
        }

        // Parcourt les éléments de la ComboBox avec foreach pour sélectionner le bon véhicule
        public static void SelectVehicle(ComboBox comboBox, int vehicleId)
        {
            foreach (object item in comboBox.Items)
            {
                Vehicle? v = item as Vehicle;
                if (v != null && v.Id == vehicleId)
                {
                    comboBox.SelectedItem = v;
                    return;
                }
            }
        }

        // Vérifie que la date est dans les limites acceptées par le contrôle DateTimePicker
        public static void SetSafeDate(DateTimePicker picker, DateTime date)
        {
            if (date >= DateTimePicker.MinimumDateTime && date <= DateTimePicker.MaximumDateTime)
            {
                picker.Value = date;
            }
            else
            {
                picker.Value = DateTime.Today;
            }
        }
    }
}
