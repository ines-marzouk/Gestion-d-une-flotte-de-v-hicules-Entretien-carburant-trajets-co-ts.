#nullable disable
namespace flotte
{
    partial class VoyagesForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlInput = new System.Windows.Forms.Panel();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtEndKm = new System.Windows.Forms.TextBox();
            this.lblEndKm = new System.Windows.Forms.Label();
            this.txtStartKm = new System.Windows.Forms.TextBox();
            this.lblStartKm = new System.Windows.Forms.Label();
            this.txtDest = new System.Windows.Forms.TextBox();
            this.lblDest = new System.Windows.Forms.Label();
            this.txtOrigin = new System.Windows.Forms.TextBox();
            this.lblOrigin = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this.txtDriver = new System.Windows.Forms.TextBox();
            this.lblDriver = new System.Windows.Forms.Label();
            this.cmbVehicle = new System.Windows.Forms.ComboBox();
            this.lblVehicle = new System.Windows.Forms.Label();
            this.voyageGrid = new System.Windows.Forms.DataGridView();
            this.pnlInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.voyageGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlInput
            // 
            this.pnlInput.BackColor = System.Drawing.Color.White;
            this.pnlInput.Controls.Add(this.btnClear);
            this.pnlInput.Controls.Add(this.btnDelete);
            this.pnlInput.Controls.Add(this.btnUpdate);
            this.pnlInput.Controls.Add(this.btnAdd);
            this.pnlInput.Controls.Add(this.txtEndKm);
            this.pnlInput.Controls.Add(this.lblEndKm);
            this.pnlInput.Controls.Add(this.txtStartKm);
            this.pnlInput.Controls.Add(this.lblStartKm);
            this.pnlInput.Controls.Add(this.txtDest);
            this.pnlInput.Controls.Add(this.lblDest);
            this.pnlInput.Controls.Add(this.txtOrigin);
            this.pnlInput.Controls.Add(this.lblOrigin);
            this.pnlInput.Controls.Add(this.dtpDate);
            this.pnlInput.Controls.Add(this.lblDate);
            this.pnlInput.Controls.Add(this.txtDriver);
            this.pnlInput.Controls.Add(this.lblDriver);
            this.pnlInput.Controls.Add(this.cmbVehicle);
            this.pnlInput.Controls.Add(this.lblVehicle);
            this.pnlInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInput.Location = new System.Drawing.Point(0, 0);
            this.pnlInput.Name = "pnlInput";
            this.pnlInput.Size = new System.Drawing.Size(1040, 120);
            this.pnlInput.TabIndex = 0;
            // 
            // btnClear
            // 
            this.btnClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(149, 165, 166);
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(915, 64);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(108, 36);
            this.btnClear.TabIndex = 17;
            this.btnClear.Text = "Effacer";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(795, 64);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(108, 36);
            this.btnDelete.TabIndex = 16;
            this.btnDelete.Text = "Supprimer";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(915, 16);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(108, 36);
            this.btnUpdate.TabIndex = 15;
            this.btnUpdate.Text = "Modifier";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(795, 16);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(108, 36);
            this.btnAdd.TabIndex = 14;
            this.btnAdd.Text = "Ajouter";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtEndKm
            // 
            this.txtEndKm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEndKm.Location = new System.Drawing.Point(675, 68);
            this.txtEndKm.Name = "txtEndKm";
            this.txtEndKm.Size = new System.Drawing.Size(90, 23);
            this.txtEndKm.TabIndex = 13;
            // 
            // lblEndKm
            // 
            this.lblEndKm.AutoSize = true;
            this.lblEndKm.ForeColor = System.Drawing.Color.FromArgb(50, 60, 90);
            this.lblEndKm.Location = new System.Drawing.Point(612, 71);
            this.lblEndKm.Name = "lblEndKm";
            this.lblEndKm.Size = new System.Drawing.Size(57, 15);
            this.lblEndKm.TabIndex = 12;
            this.lblEndKm.Text = "Km arr. :";
            // 
            // txtStartKm
            // 
            this.txtStartKm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStartKm.Location = new System.Drawing.Point(515, 68);
            this.txtStartKm.Name = "txtStartKm";
            this.txtStartKm.Size = new System.Drawing.Size(90, 23);
            this.txtStartKm.TabIndex = 11;
            // 
            // lblStartKm
            // 
            this.lblStartKm.AutoSize = true;
            this.lblStartKm.ForeColor = System.Drawing.Color.FromArgb(50, 60, 90);
            this.lblStartKm.Location = new System.Drawing.Point(448, 71);
            this.lblStartKm.Name = "lblStartKm";
            this.lblStartKm.Size = new System.Drawing.Size(61, 15);
            this.lblStartKm.TabIndex = 10;
            this.lblStartKm.Text = "Km dép. :";
            // 
            // txtDest
            // 
            this.txtDest.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDest.Location = new System.Drawing.Point(300, 68);
            this.txtDest.Name = "txtDest";
            this.txtDest.Size = new System.Drawing.Size(135, 23);
            this.txtDest.TabIndex = 9;
            // 
            // lblDest
            // 
            this.lblDest.AutoSize = true;
            this.lblDest.ForeColor = System.Drawing.Color.FromArgb(50, 60, 90);
            this.lblDest.Location = new System.Drawing.Point(242, 71);
            this.lblDest.Name = "lblDest";
            this.lblDest.Size = new System.Drawing.Size(52, 15);
            this.lblDest.TabIndex = 8;
            this.lblDest.Text = "Arrivée :";
            // 
            // txtOrigin
            // 
            this.txtOrigin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOrigin.Location = new System.Drawing.Point(95, 68);
            this.txtOrigin.Name = "txtOrigin";
            this.txtOrigin.Size = new System.Drawing.Size(135, 23);
            this.txtOrigin.TabIndex = 7;
            // 
            // lblOrigin
            // 
            this.lblOrigin.AutoSize = true;
            this.lblOrigin.ForeColor = System.Drawing.Color.FromArgb(50, 60, 90);
            this.lblOrigin.Location = new System.Drawing.Point(35, 71);
            this.lblOrigin.Name = "lblOrigin";
            this.lblOrigin.Size = new System.Drawing.Size(50, 15);
            this.lblOrigin.TabIndex = 6;
            this.lblOrigin.Text = "Départ :";
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(585, 22);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(150, 23);
            this.dtpDate.TabIndex = 5;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(50, 60, 90);
            this.lblDate.Location = new System.Drawing.Point(540, 25);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(39, 15);
            this.lblDate.TabIndex = 4;
            this.lblDate.Text = "Date :";
            // 
            // txtDriver
            // 
            this.txtDriver.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDriver.Location = new System.Drawing.Point(360, 22);
            this.txtDriver.Name = "txtDriver";
            this.txtDriver.Size = new System.Drawing.Size(160, 23);
            this.txtDriver.TabIndex = 3;
            // 
            // lblDriver
            // 
            this.lblDriver.AutoSize = true;
            this.lblDriver.ForeColor = System.Drawing.Color.FromArgb(50, 60, 90);
            this.lblDriver.Location = new System.Drawing.Point(278, 25);
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Size = new System.Drawing.Size(76, 15);
            this.lblDriver.TabIndex = 2;
            this.lblDriver.Text = "Conducteur :";
            // 
            // cmbVehicle
            // 
            this.cmbVehicle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVehicle.FormattingEnabled = true;
            this.cmbVehicle.Location = new System.Drawing.Point(95, 21);
            this.cmbVehicle.Name = "cmbVehicle";
            this.cmbVehicle.Size = new System.Drawing.Size(165, 23);
            this.cmbVehicle.TabIndex = 1;
            // 
            // lblVehicle
            // 
            this.lblVehicle.AutoSize = true;
            this.lblVehicle.ForeColor = System.Drawing.Color.FromArgb(50, 60, 90);
            this.lblVehicle.Location = new System.Drawing.Point(27, 25);
            this.lblVehicle.Name = "lblVehicle";
            this.lblVehicle.Size = new System.Drawing.Size(58, 15);
            this.lblVehicle.TabIndex = 0;
            this.lblVehicle.Text = "Véhicule :";
            // 
            // voyageGrid
            // 
            this.voyageGrid.AllowUserToAddRows = false;
            this.voyageGrid.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(240, 244, 252);
            this.voyageGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.voyageGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.voyageGrid.BackgroundColor = System.Drawing.Color.White;
            this.voyageGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.voyageGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.voyageGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(30, 58, 95);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.voyageGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.voyageGrid.ColumnHeadersHeight = 36;
            this.voyageGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.voyageGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.voyageGrid.EnableHeadersVisualStyles = false;
            this.voyageGrid.GridColor = System.Drawing.Color.FromArgb(220, 225, 235);
            this.voyageGrid.Location = new System.Drawing.Point(0, 120);
            this.voyageGrid.MultiSelect = false;
            this.voyageGrid.Name = "voyageGrid";
            this.voyageGrid.ReadOnly = true;
            this.voyageGrid.RowHeadersVisible = false;
            this.voyageGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.voyageGrid.Size = new System.Drawing.Size(1040, 440);
            this.voyageGrid.TabIndex = 1;
            this.voyageGrid.SelectionChanged += new System.EventHandler(this.voyageGrid_SelectionChanged);
            // 
            // VoyagesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(1040, 560);
            this.Controls.Add(this.voyageGrid);
            this.Controls.Add(this.pnlInput);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(920, 480);
            this.Name = "VoyagesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Gestion des Trajets";
            this.Load += new System.EventHandler(this.VoyagesForm_Load);
            this.pnlInput.ResumeLayout(false);
            this.pnlInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.voyageGrid)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlInput;
        private System.Windows.Forms.Label lblVehicle;
        private System.Windows.Forms.ComboBox cmbVehicle;
        private System.Windows.Forms.Label lblDriver;
        private System.Windows.Forms.TextBox txtDriver;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblOrigin;
        private System.Windows.Forms.TextBox txtOrigin;
        private System.Windows.Forms.Label lblDest;
        private System.Windows.Forms.TextBox txtDest;
        private System.Windows.Forms.Label lblStartKm;
        private System.Windows.Forms.TextBox txtStartKm;
        private System.Windows.Forms.Label lblEndKm;
        private System.Windows.Forms.TextBox txtEndKm;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView voyageGrid;
    }
}
