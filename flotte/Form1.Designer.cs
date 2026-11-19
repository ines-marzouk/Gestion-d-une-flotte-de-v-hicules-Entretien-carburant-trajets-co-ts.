namespace flotte
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            matriculeText = new TextBox();
            marqueText = new TextBox();
            modeleText = new TextBox();
            kilometrageText = new TextBox();
            nextServiceText = new TextBox();
            vehicleGrid = new DataGridView();
            addButton = new Button();
            updateButton = new Button();
            deleteButton = new Button();

            Text = "Gestion des véhicules";
            ClientSize = new Size(900, 520);
            StartPosition = FormStartPosition.CenterScreen;

            var matriculeLabel = new Label { Text = "Matricule", Location = new Point(20, 20), Size = new Size(80, 22) };
            matriculeText.Location = new Point(100, 16); matriculeText.Size = new Size(180, 27);
            var marqueLabel = new Label { Text = "Marque", Location = new Point(300, 20), Size = new Size(60, 22) };
            marqueText.Location = new Point(360, 16); marqueText.Size = new Size(180, 27);
            var modeleLabel = new Label { Text = "Modèle", Location = new Point(560, 20), Size = new Size(60, 22) };
            modeleText.Location = new Point(620, 16); modeleText.Size = new Size(180, 27);

            var kilometrageLabel = new Label { Text = "Kilométrage", Location = new Point(20, 60), Size = new Size(90, 22) };
            kilometrageText.Location = new Point(110, 56); kilometrageText.Size = new Size(170, 27);
            var nextServiceLabel = new Label { Text = "Prochaine révision", Location = new Point(300, 60), Size = new Size(120, 22) };
            nextServiceText.Location = new Point(420, 56); nextServiceText.Size = new Size(170, 27);

            addButton.Text = "Ajouter"; addButton.Location = new Point(620, 54); addButton.Size = new Size(90, 32);
            addButton.Click += AddVehicle_Click;
            updateButton.Text = "Modifier"; updateButton.Location = new Point(720, 54); updateButton.Size = new Size(90, 32);
            updateButton.Click += UpdateVehicle_Click;

            vehicleGrid.Location = new Point(20, 100); vehicleGrid.Size = new Size(860, 340);
            vehicleGrid.ReadOnly = true; vehicleGrid.AllowUserToAddRows = false;
            vehicleGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            vehicleGrid.MultiSelect = false; vehicleGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            vehicleGrid.SelectionChanged += VehicleGrid_SelectionChanged;

            deleteButton.Text = "Supprimer"; deleteButton.Location = new Point(20, 450); deleteButton.Size = new Size(100, 32);
            deleteButton.Click += DeleteVehicle_Click;

            Controls.AddRange(new Control[]
            {
                matriculeLabel, matriculeText, marqueLabel, marqueText, modeleLabel, modeleText,
                kilometrageLabel, kilometrageText, nextServiceLabel, nextServiceText,
                addButton, updateButton, vehicleGrid, deleteButton
            });
        }

        private TextBox matriculeText;
        private TextBox marqueText;
        private TextBox modeleText;
        private TextBox kilometrageText;
        private TextBox nextServiceText;
        private DataGridView vehicleGrid;
        private Button addButton;
        private Button updateButton;
        private Button deleteButton;

        #endregion
    }
}
