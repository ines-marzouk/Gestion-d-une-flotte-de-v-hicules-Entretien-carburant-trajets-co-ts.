#nullable disable
namespace flotte
{
    partial class MaintenanceForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            pnlInput = new Panel();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            txtNotes = new TextBox();
            lblNotes = new Label();
            txtKm = new TextBox();
            lblKm = new Label();
            txtPrix = new TextBox();
            lblPrix = new Label();
            txtType = new TextBox();
            lblType = new Label();
            dtpDate = new DateTimePicker();
            lblDate = new Label();
            cmbVehicle = new ComboBox();
            lblVehicle = new Label();
            maintenanceGrid = new DataGridView();
            pnlInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)maintenanceGrid).BeginInit();
            SuspendLayout();
            // 
            // pnlInput
            // 
            pnlInput.BackColor = Color.White;
            pnlInput.Controls.Add(btnClear);
            pnlInput.Controls.Add(btnDelete);
            pnlInput.Controls.Add(btnUpdate);
            pnlInput.Controls.Add(btnAdd);
            pnlInput.Controls.Add(txtNotes);
            pnlInput.Controls.Add(lblNotes);
            pnlInput.Controls.Add(txtKm);
            pnlInput.Controls.Add(lblKm);
            pnlInput.Controls.Add(txtPrix);
            pnlInput.Controls.Add(lblPrix);
            pnlInput.Controls.Add(txtType);
            pnlInput.Controls.Add(lblType);
            pnlInput.Controls.Add(dtpDate);
            pnlInput.Controls.Add(lblDate);
            pnlInput.Controls.Add(cmbVehicle);
            pnlInput.Controls.Add(lblVehicle);
            pnlInput.Dock = DockStyle.Top;
            pnlInput.Location = new Point(0, 0);
            pnlInput.Margin = new Padding(3, 4, 3, 4);
            pnlInput.Name = "pnlInput";
            pnlInput.Size = new Size(1189, 160);
            pnlInput.TabIndex = 0;
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClear.BackColor = Color.FromArgb(149, 165, 166);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(1046, 85);
            btnClear.Margin = new Padding(3, 4, 3, 4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(123, 48);
            btnClear.TabIndex = 15;
            btnClear.Text = "Effacer";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.BackColor = Color.FromArgb(231, 76, 60);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(909, 85);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(123, 48);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "Supprimer";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUpdate.BackColor = Color.FromArgb(52, 152, 219);
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(1046, 21);
            btnUpdate.Margin = new Padding(3, 4, 3, 4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(123, 48);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "Modifier";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.BackColor = Color.FromArgb(39, 174, 96);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(909, 21);
            btnAdd.Margin = new Padding(3, 4, 3, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(123, 48);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Ajouter";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtNotes
            // 
            txtNotes.BorderStyle = BorderStyle.FixedSingle;
            txtNotes.Location = new Point(543, 91);
            txtNotes.Margin = new Padding(3, 4, 3, 4);
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(337, 27);
            txtNotes.TabIndex = 11;
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.ForeColor = Color.FromArgb(50, 60, 90);
            lblNotes.Location = new Point(486, 95);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(55, 20);
            lblNotes.TabIndex = 10;
            lblNotes.Text = "Notes :";
            // 
            // txtKm
            // 
            txtKm.BorderStyle = BorderStyle.FixedSingle;
            txtKm.Location = new Point(343, 91);
            txtKm.Margin = new Padding(3, 4, 3, 4);
            txtKm.Name = "txtKm";
            txtKm.Size = new Size(125, 27);
            txtKm.TabIndex = 9;
            // 
            // lblKm
            // 
            lblKm.AutoSize = true;
            lblKm.ForeColor = Color.FromArgb(50, 60, 90);
            lblKm.Location = new Point(246, 95);
            lblKm.Name = "lblKm";
            lblKm.Size = new Size(98, 20);
            lblKm.TabIndex = 8;
            lblKm.Text = "Kilométrage :";
            // 
            // txtPrix
            // 
            txtPrix.BorderStyle = BorderStyle.FixedSingle;
            txtPrix.Location = new Point(109, 91);
            txtPrix.Margin = new Padding(3, 4, 3, 4);
            txtPrix.Name = "txtPrix";
            txtPrix.Size = new Size(120, 27);
            txtPrix.TabIndex = 7;
            // 
            // lblPrix
            // 
            lblPrix.AutoSize = true;
            lblPrix.ForeColor = Color.FromArgb(50, 60, 90);
            lblPrix.Location = new Point(27, 95);
            lblPrix.Name = "lblPrix";
            lblPrix.Size = new Size(72, 20);
            lblPrix.TabIndex = 6;
            lblPrix.Text = "Prix (DT) :";

            // 
            // txtType
            // 
            txtType.BorderStyle = BorderStyle.FixedSingle;
            txtType.Location = new Point(611, 29);
            txtType.Margin = new Padding(3, 4, 3, 4);
            txtType.Name = "txtType";
            txtType.Size = new Size(268, 27);
            txtType.TabIndex = 5;
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.ForeColor = Color.FromArgb(50, 60, 90);
            lblType.Location = new Point(558, 33);
            lblType.Name = "lblType";
            lblType.Size = new Size(47, 20);
            lblType.TabIndex = 4;
            lblType.Text = "Type :";
            // 
            // dtpDate
            // 
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(371, 29);
            dtpDate.Margin = new Padding(3, 4, 3, 4);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(165, 27);
            dtpDate.TabIndex = 3;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.ForeColor = Color.FromArgb(50, 60, 90);
            lblDate.Location = new Point(318, 33);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(48, 20);
            lblDate.TabIndex = 2;
            lblDate.Text = "Date :";
            // 
            // cmbVehicle
            // 
            cmbVehicle.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVehicle.FormattingEnabled = true;
            cmbVehicle.Location = new Point(109, 28);
            cmbVehicle.Margin = new Padding(3, 4, 3, 4);
            cmbVehicle.Name = "cmbVehicle";
            cmbVehicle.Size = new Size(188, 28);
            cmbVehicle.TabIndex = 1;
            // 
            // lblVehicle
            // 
            lblVehicle.AutoSize = true;
            lblVehicle.ForeColor = Color.FromArgb(50, 60, 90);
            lblVehicle.Location = new Point(31, 33);
            lblVehicle.Name = "lblVehicle";
            lblVehicle.Size = new Size(71, 20);
            lblVehicle.TabIndex = 0;
            lblVehicle.Text = "Véhicule :";
            // 
            // maintenanceGrid
            // 
            maintenanceGrid.AllowUserToAddRows = false;
            maintenanceGrid.AllowUserToDeleteRows = false;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(240, 244, 252);
            maintenanceGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            maintenanceGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            maintenanceGrid.BackgroundColor = Color.White;
            maintenanceGrid.BorderStyle = BorderStyle.None;
            maintenanceGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            maintenanceGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(30, 58, 95);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.Padding = new Padding(6, 0, 0, 0);
            maintenanceGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            maintenanceGrid.ColumnHeadersHeight = 36;
            maintenanceGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            maintenanceGrid.Dock = DockStyle.Fill;
            maintenanceGrid.EnableHeadersVisualStyles = false;
            maintenanceGrid.GridColor = Color.FromArgb(220, 225, 235);
            maintenanceGrid.Location = new Point(0, 160);
            maintenanceGrid.Margin = new Padding(3, 4, 3, 4);
            maintenanceGrid.MultiSelect = false;
            maintenanceGrid.Name = "maintenanceGrid";
            maintenanceGrid.ReadOnly = true;
            maintenanceGrid.RowHeadersVisible = false;
            maintenanceGrid.RowHeadersWidth = 51;
            maintenanceGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            maintenanceGrid.Size = new Size(1189, 587);
            maintenanceGrid.TabIndex = 1;
            maintenanceGrid.SelectionChanged += maintenanceGrid_SelectionChanged;
            // 
            // MaintenanceForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1189, 747);
            Controls.Add(maintenanceGrid);
            Controls.Add(pnlInput);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1049, 624);
            Name = "MaintenanceForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestion de l'Entretien";
            Load += MaintenanceForm_Load;
            pnlInput.ResumeLayout(false);
            pnlInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)maintenanceGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlInput;
        private System.Windows.Forms.Label lblVehicle;
        private System.Windows.Forms.ComboBox cmbVehicle;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.TextBox txtType;
        private System.Windows.Forms.Label lblPrix;
        private System.Windows.Forms.TextBox txtPrix;
        private System.Windows.Forms.Label lblKm;
        private System.Windows.Forms.TextBox txtKm;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView maintenanceGrid;
    }
}
