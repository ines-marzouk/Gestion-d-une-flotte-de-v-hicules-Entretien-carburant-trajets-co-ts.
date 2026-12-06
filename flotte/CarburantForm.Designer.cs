#nullable disable
namespace flotte
{
    partial class CarburantForm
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
            txtKm = new TextBox();
            lblKm = new Label();
            txtPrix = new TextBox();
            lblPrix = new Label();
            txtLiters = new TextBox();
            lblLiters = new Label();
            dtpDate = new DateTimePicker();
            lblDate = new Label();
            cmbVehicle = new ComboBox();
            lblVehicle = new Label();
            carburantGrid = new DataGridView();
            pnlInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)carburantGrid).BeginInit();
            SuspendLayout();
            // 
            // pnlInput
            // 
            pnlInput.BackColor = Color.White;
            pnlInput.Controls.Add(btnClear);
            pnlInput.Controls.Add(btnDelete);
            pnlInput.Controls.Add(btnUpdate);
            pnlInput.Controls.Add(btnAdd);
            pnlInput.Controls.Add(txtKm);
            pnlInput.Controls.Add(lblKm);
            pnlInput.Controls.Add(txtPrix);
            pnlInput.Controls.Add(lblPrix);
            pnlInput.Controls.Add(txtLiters);
            pnlInput.Controls.Add(lblLiters);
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
            btnClear.TabIndex = 13;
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
            btnDelete.TabIndex = 12;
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
            btnUpdate.TabIndex = 11;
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
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Ajouter";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtKm
            // 
            txtKm.BorderStyle = BorderStyle.FixedSingle;
            txtKm.Location = new Point(394, 91);
            txtKm.Margin = new Padding(3, 4, 3, 4);
            txtKm.Name = "txtKm";
            txtKm.Size = new Size(171, 27);
            txtKm.TabIndex = 9;
            // 
            // lblKm
            // 
            lblKm.AutoSize = true;
            lblKm.ForeColor = Color.FromArgb(50, 60, 90);
            lblKm.Location = new Point(295, 95);
            lblKm.Name = "lblKm";
            lblKm.Size = new Size(98, 20);
            lblKm.TabIndex = 8;
            lblKm.Text = "Kilométrage :";
            // 
            // txtPrix
            // 
            txtPrix.BorderStyle = BorderStyle.FixedSingle;
            txtPrix.Location = new Point(123, 91);
            txtPrix.Margin = new Padding(3, 4, 3, 4);
            txtPrix.Name = "txtPrix";
            txtPrix.Size = new Size(143, 27);
            txtPrix.TabIndex = 7;
            // 
            // lblPrix
            // 
            lblPrix.AutoSize = true;
            lblPrix.ForeColor = Color.FromArgb(50, 60, 90);
            lblPrix.Location = new Point(21, 95);
            lblPrix.Name = "lblPrix";
            lblPrix.Size = new Size(61, 20);
            lblPrix.TabIndex = 6;
            lblPrix.Text = "Prix / L :";

            // 
            // txtLiters
            // 
            txtLiters.BorderStyle = BorderStyle.FixedSingle;
            txtLiters.Location = new Point(657, 29);
            txtLiters.Margin = new Padding(3, 4, 3, 4);
            txtLiters.Name = "txtLiters";
            txtLiters.Size = new Size(143, 27);
            txtLiters.TabIndex = 5;
            // 
            // lblLiters
            // 
            lblLiters.AutoSize = true;
            lblLiters.ForeColor = Color.FromArgb(50, 60, 90);
            lblLiters.Location = new Point(597, 33);
            lblLiters.Name = "lblLiters";
            lblLiters.Size = new Size(51, 20);
            lblLiters.TabIndex = 4;
            lblLiters.Text = "Litres :";
            // 
            // dtpDate
            // 
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(394, 29);
            dtpDate.Margin = new Padding(3, 4, 3, 4);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(171, 27);
            dtpDate.TabIndex = 3;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.ForeColor = Color.FromArgb(50, 60, 90);
            lblDate.Location = new Point(341, 33);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(48, 20);
            lblDate.TabIndex = 2;
            lblDate.Text = "Date :";
            // 
            // cmbVehicle
            // 
            cmbVehicle.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVehicle.FormattingEnabled = true;
            cmbVehicle.Location = new Point(123, 28);
            cmbVehicle.Margin = new Padding(3, 4, 3, 4);
            cmbVehicle.Name = "cmbVehicle";
            cmbVehicle.Size = new Size(188, 28);
            cmbVehicle.TabIndex = 1;
            // 
            // lblVehicle
            // 
            lblVehicle.AutoSize = true;
            lblVehicle.ForeColor = Color.FromArgb(50, 60, 90);
            lblVehicle.Location = new Point(43, 33);
            lblVehicle.Name = "lblVehicle";
            lblVehicle.Size = new Size(71, 20);
            lblVehicle.TabIndex = 0;
            lblVehicle.Text = "Véhicule :";
            // 
            // carburantGrid
            // 
            carburantGrid.AllowUserToAddRows = false;
            carburantGrid.AllowUserToDeleteRows = false;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(240, 244, 252);
            carburantGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            carburantGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            carburantGrid.BackgroundColor = Color.White;
            carburantGrid.BorderStyle = BorderStyle.None;
            carburantGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            carburantGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(30, 58, 95);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.Padding = new Padding(6, 0, 0, 0);
            carburantGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            carburantGrid.ColumnHeadersHeight = 36;
            carburantGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            carburantGrid.Dock = DockStyle.Fill;
            carburantGrid.EnableHeadersVisualStyles = false;
            carburantGrid.GridColor = Color.FromArgb(220, 225, 235);
            carburantGrid.Location = new Point(0, 160);
            carburantGrid.Margin = new Padding(3, 4, 3, 4);
            carburantGrid.MultiSelect = false;
            carburantGrid.Name = "carburantGrid";
            carburantGrid.ReadOnly = true;
            carburantGrid.RowHeadersVisible = false;
            carburantGrid.RowHeadersWidth = 51;
            carburantGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            carburantGrid.Size = new Size(1189, 587);
            carburantGrid.TabIndex = 1;
            carburantGrid.SelectionChanged += carburantGrid_SelectionChanged;
            // 
            // CarburantForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1189, 747);
            Controls.Add(carburantGrid);
            Controls.Add(pnlInput);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1049, 624);
            Name = "CarburantForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestion du Carburant";
            Load += CarburantForm_Load;
            pnlInput.ResumeLayout(false);
            pnlInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)carburantGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlInput;
        private System.Windows.Forms.Label lblVehicle;
        private System.Windows.Forms.ComboBox cmbVehicle;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblLiters;
        private System.Windows.Forms.TextBox txtLiters;
        private System.Windows.Forms.Label lblPrix;
        private System.Windows.Forms.TextBox txtPrix;
        private System.Windows.Forms.Label lblKm;
        private System.Windows.Forms.TextBox txtKm;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView carburantGrid;
    }
}
