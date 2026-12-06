#nullable disable
namespace flotte
{
    partial class Form1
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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlStats = new Panel();
            lblStatTotalCost = new Label();
            lblStatVoyages = new Label();
            lblStatUsers = new Label();
            lblStatVehicles = new Label();
            btnVehicles = new Button();
            btnUsers = new Button();
            btnVoyages = new Button();
            btnCarburant = new Button();
            btnMaintenance = new Button();
            btnDirections = new Button();
            pnlHeader.SuspendLayout();
            pnlStats.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 58, 95);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(891, 107);
            pnlHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(200, 215, 235);
            lblSubtitle.Location = new Point(29, 64);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(372, 21);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Menu principal - Entretien, carburant, trajets et coûts";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(27, 19);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(402, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Gestion de Flotte de Véhicules";
            // 
            // pnlStats
            // 
            pnlStats.BackColor = Color.White;
            pnlStats.BorderStyle = BorderStyle.FixedSingle;
            pnlStats.Controls.Add(lblStatTotalCost);
            pnlStats.Controls.Add(lblStatVoyages);
            pnlStats.Controls.Add(lblStatUsers);
            pnlStats.Controls.Add(lblStatVehicles);
            pnlStats.Location = new Point(27, 133);
            pnlStats.Margin = new Padding(3, 4, 3, 4);
            pnlStats.Name = "pnlStats";
            pnlStats.Size = new Size(836, 93);
            pnlStats.TabIndex = 1;
            // 
            // lblStatTotalCost
            // 
            lblStatTotalCost.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStatTotalCost.ForeColor = Color.FromArgb(192, 57, 43);
            lblStatTotalCost.Location = new Point(623, 16);
            lblStatTotalCost.Name = "lblStatTotalCost";
            lblStatTotalCost.Size = new Size(200, 59);
            lblStatTotalCost.TabIndex = 3;
            lblStatTotalCost.Text = "Coût total : 0 DT";
            lblStatTotalCost.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // lblStatVoyages
            // 
            lblStatVoyages.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStatVoyages.ForeColor = Color.FromArgb(142, 68, 173);
            lblStatVoyages.Location = new Point(421, 16);
            lblStatVoyages.Name = "lblStatVoyages";
            lblStatVoyages.Size = new Size(189, 59);
            lblStatVoyages.TabIndex = 2;
            lblStatVoyages.Text = "Trajets : 0";
            lblStatVoyages.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatUsers
            // 
            lblStatUsers.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStatUsers.ForeColor = Color.FromArgb(39, 174, 96);
            lblStatUsers.Location = new Point(217, 16);
            lblStatUsers.Name = "lblStatUsers";
            lblStatUsers.Size = new Size(189, 59);
            lblStatUsers.TabIndex = 1;
            lblStatUsers.Text = "Conducteurs : 0";
            lblStatUsers.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatVehicles
            // 
            lblStatVehicles.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStatVehicles.ForeColor = Color.FromArgb(41, 128, 185);
            lblStatVehicles.Location = new Point(14, 16);
            lblStatVehicles.Name = "lblStatVehicles";
            lblStatVehicles.Size = new Size(189, 59);
            lblStatVehicles.TabIndex = 0;
            lblStatVehicles.Text = "Véhicules : 0";
            lblStatVehicles.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnVehicles
            // 
            btnVehicles.BackColor = Color.FromArgb(41, 128, 185);
            btnVehicles.Cursor = Cursors.Hand;
            btnVehicles.FlatAppearance.BorderSize = 0;
            btnVehicles.FlatStyle = FlatStyle.Flat;
            btnVehicles.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnVehicles.ForeColor = Color.White;
            btnVehicles.Location = new Point(27, 256);
            btnVehicles.Margin = new Padding(3, 4, 3, 4);
            btnVehicles.Name = "btnVehicles";
            btnVehicles.Size = new Size(261, 147);
            btnVehicles.TabIndex = 2;
            btnVehicles.Text = "Véhicules\r\nGérer le parc";
            btnVehicles.UseVisualStyleBackColor = false;
            btnVehicles.Click += btnVehicles_Click;
            // 
            // btnUsers
            // 
            btnUsers.BackColor = Color.FromArgb(39, 174, 96);
            btnUsers.Cursor = Cursors.Hand;
            btnUsers.FlatAppearance.BorderSize = 0;
            btnUsers.FlatStyle = FlatStyle.Flat;
            btnUsers.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnUsers.ForeColor = Color.White;
            btnUsers.Location = new Point(315, 256);
            btnUsers.Margin = new Padding(3, 4, 3, 4);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(261, 147);
            btnUsers.TabIndex = 3;
            btnUsers.Text = "Conducteurs\r\nGérer les chauffeurs";
            btnUsers.UseVisualStyleBackColor = false;
            btnUsers.Click += btnUsers_Click;
            // 
            // btnVoyages
            // 
            btnVoyages.BackColor = Color.FromArgb(142, 68, 173);
            btnVoyages.Cursor = Cursors.Hand;
            btnVoyages.FlatAppearance.BorderSize = 0;
            btnVoyages.FlatStyle = FlatStyle.Flat;
            btnVoyages.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnVoyages.ForeColor = Color.White;
            btnVoyages.Location = new Point(603, 256);
            btnVoyages.Margin = new Padding(3, 4, 3, 4);
            btnVoyages.Name = "btnVoyages";
            btnVoyages.Size = new Size(261, 147);
            btnVoyages.TabIndex = 4;
            btnVoyages.Text = "Trajets\r\nSuivi des voyages";
            btnVoyages.UseVisualStyleBackColor = false;
            btnVoyages.Click += btnVoyages_Click;
            // 
            // btnCarburant
            // 
            btnCarburant.BackColor = Color.FromArgb(230, 126, 34);
            btnCarburant.Cursor = Cursors.Hand;
            btnCarburant.FlatAppearance.BorderSize = 0;
            btnCarburant.FlatStyle = FlatStyle.Flat;
            btnCarburant.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCarburant.ForeColor = Color.White;
            btnCarburant.Location = new Point(27, 432);
            btnCarburant.Margin = new Padding(3, 4, 3, 4);
            btnCarburant.Name = "btnCarburant";
            btnCarburant.Size = new Size(261, 147);
            btnCarburant.TabIndex = 5;
            btnCarburant.Text = "Carburant\r\nPleins et coûts";
            btnCarburant.UseVisualStyleBackColor = false;
            btnCarburant.Click += btnCarburant_Click;
            // 
            // btnMaintenance
            // 
            btnMaintenance.BackColor = Color.FromArgb(192, 57, 43);
            btnMaintenance.Cursor = Cursors.Hand;
            btnMaintenance.FlatAppearance.BorderSize = 0;
            btnMaintenance.FlatStyle = FlatStyle.Flat;
            btnMaintenance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnMaintenance.ForeColor = Color.White;
            btnMaintenance.Location = new Point(315, 432);
            btnMaintenance.Margin = new Padding(3, 4, 3, 4);
            btnMaintenance.Name = "btnMaintenance";
            btnMaintenance.Size = new Size(261, 147);
            btnMaintenance.TabIndex = 6;
            btnMaintenance.Text = "Entretien\r\nRévisions et pannes";
            btnMaintenance.UseVisualStyleBackColor = false;
            btnMaintenance.Click += btnMaintenance_Click;
            // 
            // btnDirections
            // 
            btnDirections.BackColor = Color.FromArgb(52, 73, 94);
            btnDirections.Cursor = Cursors.Hand;
            btnDirections.FlatAppearance.BorderSize = 0;
            btnDirections.FlatStyle = FlatStyle.Flat;
            btnDirections.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDirections.ForeColor = Color.White;
            btnDirections.Location = new Point(603, 432);
            btnDirections.Margin = new Padding(3, 4, 3, 4);
            btnDirections.Name = "btnDirections";
            btnDirections.Size = new Size(261, 147);
            btnDirections.TabIndex = 7;
            btnDirections.Text = "Directions\r\nServices et agences";
            btnDirections.UseVisualStyleBackColor = false;
            btnDirections.Click += btnDirections_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(891, 620);
            Controls.Add(btnDirections);
            Controls.Add(btnMaintenance);
            Controls.Add(btnCarburant);
            Controls.Add(btnVoyages);
            Controls.Add(btnUsers);
            Controls.Add(btnVehicles);
            Controls.Add(pnlStats);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion de Flotte de Véhicules - Accueil";
            Load += Form1_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlStats.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.Label lblStatVehicles;
        private System.Windows.Forms.Label lblStatUsers;
        private System.Windows.Forms.Label lblStatVoyages;
        private System.Windows.Forms.Label lblStatTotalCost;
        private System.Windows.Forms.Button btnVehicles;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnVoyages;
        private System.Windows.Forms.Button btnCarburant;
        private System.Windows.Forms.Button btnMaintenance;
        private System.Windows.Forms.Button btnDirections;
    }
}
