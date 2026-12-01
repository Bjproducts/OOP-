namespace LAB02_practice
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.UI_NewArenaBtn = new System.Windows.Forms.Button();
            this.UI_DroneCountLabel = new System.Windows.Forms.Label();
            this.UI_DroneCountNud = new System.Windows.Forms.NumericUpDown();
            this.UI_DragLabel = new System.Windows.Forms.Label();
            this.UI_DragNud = new System.Windows.Forms.NumericUpDown();
            this.UI_SortGroupBox = new System.Windows.Forms.GroupBox();
            this.UI_TotalCollisionsRb = new System.Windows.Forms.RadioButton();
            this.UI_CollisionsRb = new System.Windows.Forms.RadioButton();
            this.UI_EnergyRb = new System.Windows.Forms.RadioButton();
            this.UI_RadiusRb = new System.Windows.Forms.RadioButton();
            this.UI_DroneGrid = new System.Windows.Forms.DataGridView();
            this.UI_InstructionsLabel = new System.Windows.Forms.Label();
            this.UI_Timer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.UI_DroneCountNud)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UI_DragNud)).BeginInit();
            this.UI_SortGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.UI_DroneGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // UI_NewArenaBtn
            // 
            this.UI_NewArenaBtn.Location = new System.Drawing.Point(9, 10);
            this.UI_NewArenaBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.UI_NewArenaBtn.Name = "UI_NewArenaBtn";
            this.UI_NewArenaBtn.Size = new System.Drawing.Size(86, 29);
            this.UI_NewArenaBtn.TabIndex = 0;
            this.UI_NewArenaBtn.Text = "New Arena";
            this.UI_NewArenaBtn.UseVisualStyleBackColor = true;
            this.UI_NewArenaBtn.Click += new System.EventHandler(this.UI_NewArenaBtn_Click);
            // 
            // UI_DroneCountLabel
            // 
            this.UI_DroneCountLabel.AutoSize = true;
            this.UI_DroneCountLabel.Location = new System.Drawing.Point(109, 18);
            this.UI_DroneCountLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.UI_DroneCountLabel.Name = "UI_DroneCountLabel";
            this.UI_DroneCountLabel.Size = new System.Drawing.Size(69, 13);
            this.UI_DroneCountLabel.TabIndex = 1;
            this.UI_DroneCountLabel.Text = "Drone count:";
            // 
            // UI_DroneCountNud
            // 
            this.UI_DroneCountNud.Location = new System.Drawing.Point(172, 16);
            this.UI_DroneCountNud.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.UI_DroneCountNud.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.UI_DroneCountNud.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.UI_DroneCountNud.Name = "UI_DroneCountNud";
            this.UI_DroneCountNud.Size = new System.Drawing.Size(45, 20);
            this.UI_DroneCountNud.TabIndex = 2;
            this.UI_DroneCountNud.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // UI_DragLabel
            // 
            this.UI_DragLabel.AutoSize = true;
            this.UI_DragLabel.Location = new System.Drawing.Point(232, 18);
            this.UI_DragLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.UI_DragLabel.Name = "UI_DragLabel";
            this.UI_DragLabel.Size = new System.Drawing.Size(33, 13);
            this.UI_DragLabel.TabIndex = 3;
            this.UI_DragLabel.Text = "Drag:";
            // 
            // UI_DragNud
            // 
            this.UI_DragNud.DecimalPlaces = 3;
            this.UI_DragNud.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.UI_DragNud.Location = new System.Drawing.Point(266, 16);
            this.UI_DragNud.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.UI_DragNud.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.UI_DragNud.Minimum = new decimal(new int[] {
            900,
            0,
            0,
            196608});
            this.UI_DragNud.Name = "UI_DragNud";
            this.UI_DragNud.Size = new System.Drawing.Size(54, 20);
            this.UI_DragNud.TabIndex = 4;
            this.UI_DragNud.Value = new decimal(new int[] {
            995,
            0,
            0,
            196608});
            this.UI_DragNud.ValueChanged += new System.EventHandler(this.UI_DragNud_ValueChanged);
            // 
            // UI_SortGroupBox
            // 
            this.UI_SortGroupBox.Controls.Add(this.UI_TotalCollisionsRb);
            this.UI_SortGroupBox.Controls.Add(this.UI_CollisionsRb);
            this.UI_SortGroupBox.Controls.Add(this.UI_EnergyRb);
            this.UI_SortGroupBox.Controls.Add(this.UI_RadiusRb);
            this.UI_SortGroupBox.Location = new System.Drawing.Point(9, 49);
            this.UI_SortGroupBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.UI_SortGroupBox.Name = "UI_SortGroupBox";
            this.UI_SortGroupBox.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.UI_SortGroupBox.Size = new System.Drawing.Size(311, 47);
            this.UI_SortGroupBox.TabIndex = 5;
            this.UI_SortGroupBox.TabStop = false;
            this.UI_SortGroupBox.Text = "Sort Mode";
            this.UI_SortGroupBox.Enter += new System.EventHandler(this.UI_SortGroupBox_Enter);
            // 
            // UI_TotalCollisionsRb
            // 
            this.UI_TotalCollisionsRb.AutoSize = true;
            this.UI_TotalCollisionsRb.Location = new System.Drawing.Point(208, 20);
            this.UI_TotalCollisionsRb.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.UI_TotalCollisionsRb.Name = "UI_TotalCollisionsRb";
            this.UI_TotalCollisionsRb.Size = new System.Drawing.Size(95, 17);
            this.UI_TotalCollisionsRb.TabIndex = 3;
            this.UI_TotalCollisionsRb.Text = "Total Collisions";
            this.UI_TotalCollisionsRb.UseVisualStyleBackColor = true;
            this.UI_TotalCollisionsRb.Click += new System.EventHandler(this.UI_SortRadio_Click);
            // 
            // UI_CollisionsRb
            // 
            this.UI_CollisionsRb.AutoSize = true;
            this.UI_CollisionsRb.Location = new System.Drawing.Point(135, 20);
            this.UI_CollisionsRb.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.UI_CollisionsRb.Name = "UI_CollisionsRb";
            this.UI_CollisionsRb.Size = new System.Drawing.Size(68, 17);
            this.UI_CollisionsRb.TabIndex = 2;
            this.UI_CollisionsRb.Text = "Collisions";
            this.UI_CollisionsRb.UseVisualStyleBackColor = true;
            this.UI_CollisionsRb.Click += new System.EventHandler(this.UI_SortRadio_Click);
            // 
            // UI_EnergyRb
            // 
            this.UI_EnergyRb.AutoSize = true;
            this.UI_EnergyRb.Location = new System.Drawing.Point(71, 20);
            this.UI_EnergyRb.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.UI_EnergyRb.Name = "UI_EnergyRb";
            this.UI_EnergyRb.Size = new System.Drawing.Size(58, 17);
            this.UI_EnergyRb.TabIndex = 1;
            this.UI_EnergyRb.Text = "Energy";
            this.UI_EnergyRb.UseVisualStyleBackColor = true;
            this.UI_EnergyRb.Click += new System.EventHandler(this.UI_SortRadio_Click);
            // 
            // UI_RadiusRb
            // 
            this.UI_RadiusRb.AutoSize = true;
            this.UI_RadiusRb.Checked = true;
            this.UI_RadiusRb.Location = new System.Drawing.Point(9, 20);
            this.UI_RadiusRb.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.UI_RadiusRb.Name = "UI_RadiusRb";
            this.UI_RadiusRb.Size = new System.Drawing.Size(58, 17);
            this.UI_RadiusRb.TabIndex = 0;
            this.UI_RadiusRb.TabStop = true;
            this.UI_RadiusRb.Text = "Radius";
            this.UI_RadiusRb.UseVisualStyleBackColor = true;
            this.UI_RadiusRb.Click += new System.EventHandler(this.UI_SortRadio_Click);
            // 
            // UI_DroneGrid
            // 
            this.UI_DroneGrid.AllowUserToAddRows = false;
            this.UI_DroneGrid.AllowUserToDeleteRows = false;
            this.UI_DroneGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.UI_DroneGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.UI_DroneGrid.Location = new System.Drawing.Point(9, 104);
            this.UI_DroneGrid.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.UI_DroneGrid.Name = "UI_DroneGrid";
            this.UI_DroneGrid.ReadOnly = true;
            this.UI_DroneGrid.RowHeadersVisible = false;
            this.UI_DroneGrid.Size = new System.Drawing.Size(311, 228);
            this.UI_DroneGrid.TabIndex = 6;
            // 
            // UI_InstructionsLabel
            // 
            this.UI_InstructionsLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.UI_InstructionsLabel.Location = new System.Drawing.Point(9, 338);
            this.UI_InstructionsLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.UI_InstructionsLabel.Name = "UI_InstructionsLabel";
            this.UI_InstructionsLabel.Size = new System.Drawing.Size(311, 39);
            this.UI_InstructionsLabel.TabIndex = 7;
            this.UI_InstructionsLabel.Text = "R = Recharge | S = Radius | E = Energy | C = Collisions | T = Total | Delete = Re" +
    "move disabled";
            // 
            // UI_Timer
            // 
            this.UI_Timer.Interval = 35;
            this.UI_Timer.Tick += new System.EventHandler(this.UI_Timer_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(329, 384);
            this.Controls.Add(this.UI_InstructionsLabel);
            this.Controls.Add(this.UI_DroneGrid);
            this.Controls.Add(this.UI_SortGroupBox);
            this.Controls.Add(this.UI_DragNud);
            this.Controls.Add(this.UI_DragLabel);
            this.Controls.Add(this.UI_DroneCountNud);
            this.Controls.Add(this.UI_DroneCountLabel);
            this.Controls.Add(this.UI_NewArenaBtn);
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.Text = "Drone Arena";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.UI_DroneCountNud)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UI_DragNud)).EndInit();
            this.UI_SortGroupBox.ResumeLayout(false);
            this.UI_SortGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.UI_DroneGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button UI_NewArenaBtn;
        private System.Windows.Forms.Label UI_DroneCountLabel;
        private System.Windows.Forms.NumericUpDown UI_DroneCountNud;
        private System.Windows.Forms.Label UI_DragLabel;
        private System.Windows.Forms.NumericUpDown UI_DragNud;
        private System.Windows.Forms.GroupBox UI_SortGroupBox;
        private System.Windows.Forms.RadioButton UI_RadiusRb;
        private System.Windows.Forms.RadioButton UI_EnergyRb;
        private System.Windows.Forms.RadioButton UI_CollisionsRb;
        private System.Windows.Forms.RadioButton UI_TotalCollisionsRb;
        private System.Windows.Forms.DataGridView UI_DroneGrid;
        private System.Windows.Forms.Label UI_InstructionsLabel;
        private System.Windows.Forms.Timer UI_Timer;
    }
}