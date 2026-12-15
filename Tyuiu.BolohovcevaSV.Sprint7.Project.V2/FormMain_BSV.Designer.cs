namespace Tyuiu.BolohovcevaSV.Sprint7.Project.V2
{
    partial class FormMain_BSV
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
            panelMenu_BSV = new Panel();
            buttonAbout_BSV = new Button();
            labelAppName_BSV = new Label();
            buttonDashboard_BSV = new Button();
            buttonSuppliers_BSV = new Button();
            buttonOwners_BSV = new Button();
            buttonStores_BSV = new Button();
            panelMain_BSV = new Panel();
            panelContent_BSV = new Panel();
            tableLayoutDashboard_BSV = new TableLayoutPanel();
            dataGrid_BSV = new DataGridView();
            panelTop_BSV = new Panel();
            buttonAdd_BSV = new Button();
            buttonSave_BSV = new Button();
            buttonOpen_BSV = new Button();
            labelPageTitle_BSV = new Label();
            openFileDialog_BSV = new OpenFileDialog();
            saveFileDialog_BSV = new SaveFileDialog();
            panelMenu_BSV.SuspendLayout();
            panelMain_BSV.SuspendLayout();
            panelContent_BSV.SuspendLayout();
            tableLayoutDashboard_BSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGrid_BSV).BeginInit();
            panelTop_BSV.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu_BSV
            // 
            panelMenu_BSV.BackColor = Color.FromArgb(30, 43, 65);
            panelMenu_BSV.Controls.Add(buttonAbout_BSV);
            panelMenu_BSV.Controls.Add(labelAppName_BSV);
            panelMenu_BSV.Controls.Add(buttonDashboard_BSV);
            panelMenu_BSV.Controls.Add(buttonSuppliers_BSV);
            panelMenu_BSV.Controls.Add(buttonOwners_BSV);
            panelMenu_BSV.Controls.Add(buttonStores_BSV);
            panelMenu_BSV.Dock = DockStyle.Left;
            panelMenu_BSV.Location = new Point(0, 0);
            panelMenu_BSV.Name = "panelMenu_BSV";
            panelMenu_BSV.Size = new Size(220, 603);
            panelMenu_BSV.TabIndex = 0;
            // 
            // buttonAbout_BSV
            // 
            buttonAbout_BSV.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            buttonAbout_BSV.FlatStyle = FlatStyle.Flat;
            buttonAbout_BSV.ForeColor = Color.White;
            buttonAbout_BSV.Location = new Point(0, 545);
            buttonAbout_BSV.Name = "buttonAbout_BSV";
            buttonAbout_BSV.Size = new Size(220, 50);
            buttonAbout_BSV.TabIndex = 6;
            buttonAbout_BSV.Text = "О программе";
            buttonAbout_BSV.TextAlign = ContentAlignment.MiddleLeft;
            buttonAbout_BSV.UseVisualStyleBackColor = true;
            buttonAbout_BSV.Click += buttonAbout_BSV_Click;
            // 
            // labelAppName_BSV
            // 
            labelAppName_BSV.Font = new Font("Segoe UI Black", 15F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelAppName_BSV.ForeColor = Color.White;
            labelAppName_BSV.Location = new Point(0, 0);
            labelAppName_BSV.Name = "labelAppName_BSV";
            labelAppName_BSV.Size = new Size(220, 65);
            labelAppName_BSV.TabIndex = 1;
            labelAppName_BSV.Text = "Сеть магазинов";
            labelAppName_BSV.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonDashboard_BSV
            // 
            buttonDashboard_BSV.FlatStyle = FlatStyle.Flat;
            buttonDashboard_BSV.ForeColor = Color.White;
            buttonDashboard_BSV.Location = new Point(0, 100);
            buttonDashboard_BSV.Name = "buttonDashboard_BSV";
            buttonDashboard_BSV.Size = new Size(220, 50);
            buttonDashboard_BSV.TabIndex = 1;
            buttonDashboard_BSV.Text = "Главная";
            buttonDashboard_BSV.TextAlign = ContentAlignment.MiddleLeft;
            buttonDashboard_BSV.UseVisualStyleBackColor = true;
            // 
            // buttonSuppliers_BSV
            // 
            buttonSuppliers_BSV.FlatStyle = FlatStyle.Flat;
            buttonSuppliers_BSV.ForeColor = Color.White;
            buttonSuppliers_BSV.Location = new Point(0, 265);
            buttonSuppliers_BSV.Name = "buttonSuppliers_BSV";
            buttonSuppliers_BSV.Size = new Size(220, 50);
            buttonSuppliers_BSV.TabIndex = 4;
            buttonSuppliers_BSV.Text = "Поставщики";
            buttonSuppliers_BSV.TextAlign = ContentAlignment.MiddleLeft;
            buttonSuppliers_BSV.UseVisualStyleBackColor = true;
            buttonSuppliers_BSV.Click += buttonSuppliers_BSV_Click;
            // 
            // buttonOwners_BSV
            // 
            buttonOwners_BSV.FlatStyle = FlatStyle.Flat;
            buttonOwners_BSV.ForeColor = Color.White;
            buttonOwners_BSV.Location = new Point(0, 155);
            buttonOwners_BSV.Name = "buttonOwners_BSV";
            buttonOwners_BSV.Size = new Size(220, 50);
            buttonOwners_BSV.TabIndex = 2;
            buttonOwners_BSV.Text = "Владельцы";
            buttonOwners_BSV.TextAlign = ContentAlignment.MiddleLeft;
            buttonOwners_BSV.UseVisualStyleBackColor = true;
            buttonOwners_BSV.Click += buttonOwners_BSV_Click;
            // 
            // buttonStores_BSV
            // 
            buttonStores_BSV.BackColor = Color.FromArgb(30, 43, 65);
            buttonStores_BSV.FlatStyle = FlatStyle.Flat;
            buttonStores_BSV.ForeColor = Color.White;
            buttonStores_BSV.Location = new Point(0, 210);
            buttonStores_BSV.Name = "buttonStores_BSV";
            buttonStores_BSV.Size = new Size(220, 50);
            buttonStores_BSV.TabIndex = 3;
            buttonStores_BSV.Text = "Магазины";
            buttonStores_BSV.TextAlign = ContentAlignment.MiddleLeft;
            buttonStores_BSV.UseVisualStyleBackColor = false;
            buttonStores_BSV.Click += buttonStores_BSV_Click;
            // 
            // panelMain_BSV
            // 
            panelMain_BSV.Controls.Add(panelContent_BSV);
            panelMain_BSV.Controls.Add(panelTop_BSV);
            panelMain_BSV.Dock = DockStyle.Fill;
            panelMain_BSV.Location = new Point(220, 0);
            panelMain_BSV.Name = "panelMain_BSV";
            panelMain_BSV.Size = new Size(762, 603);
            panelMain_BSV.TabIndex = 1;
            // 
            // panelContent_BSV
            // 
            panelContent_BSV.AutoScroll = true;
            panelContent_BSV.Controls.Add(tableLayoutDashboard_BSV);
            panelContent_BSV.Dock = DockStyle.Fill;
            panelContent_BSV.Location = new Point(0, 65);
            panelContent_BSV.Name = "panelContent_BSV";
            panelContent_BSV.Size = new Size(762, 538);
            panelContent_BSV.TabIndex = 1;
            // 
            // tableLayoutDashboard_BSV
            // 
            tableLayoutDashboard_BSV.AutoScroll = true;
            tableLayoutDashboard_BSV.ColumnCount = 2;
            tableLayoutDashboard_BSV.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutDashboard_BSV.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutDashboard_BSV.Controls.Add(dataGrid_BSV, 0, 0);
            tableLayoutDashboard_BSV.Dock = DockStyle.Fill;
            tableLayoutDashboard_BSV.Location = new Point(0, 0);
            tableLayoutDashboard_BSV.Name = "tableLayoutDashboard_BSV";
            tableLayoutDashboard_BSV.RowCount = 3;
            tableLayoutDashboard_BSV.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutDashboard_BSV.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutDashboard_BSV.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutDashboard_BSV.Size = new Size(762, 538);
            tableLayoutDashboard_BSV.TabIndex = 0;
            // 
            // dataGrid_BSV
            // 
            dataGrid_BSV.AllowUserToAddRows = false;
            dataGrid_BSV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGrid_BSV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGrid_BSV.Dock = DockStyle.Fill;
            dataGrid_BSV.Location = new Point(3, 3);
            dataGrid_BSV.Name = "dataGrid_BSV";
            dataGrid_BSV.ReadOnly = true;
            dataGrid_BSV.RowHeadersWidth = 51;
            dataGrid_BSV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGrid_BSV.Size = new Size(375, 253);
            dataGrid_BSV.TabIndex = 0;
            // 
            // panelTop_BSV
            // 
            panelTop_BSV.BackColor = Color.White;
            panelTop_BSV.Controls.Add(buttonAdd_BSV);
            panelTop_BSV.Controls.Add(buttonSave_BSV);
            panelTop_BSV.Controls.Add(buttonOpen_BSV);
            panelTop_BSV.Controls.Add(labelPageTitle_BSV);
            panelTop_BSV.Dock = DockStyle.Top;
            panelTop_BSV.Location = new Point(0, 0);
            panelTop_BSV.Name = "panelTop_BSV";
            panelTop_BSV.Size = new Size(762, 65);
            panelTop_BSV.TabIndex = 0;
            // 
            // buttonAdd_BSV
            // 
            buttonAdd_BSV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonAdd_BSV.BackColor = SystemColors.ActiveCaption;
            buttonAdd_BSV.FlatAppearance.BorderColor = Color.FromArgb(30, 43, 65);
            buttonAdd_BSV.FlatAppearance.BorderSize = 2;
            buttonAdd_BSV.FlatStyle = FlatStyle.Flat;
            buttonAdd_BSV.Location = new Point(285, 10);
            buttonAdd_BSV.Name = "buttonAdd_BSV";
            buttonAdd_BSV.Size = new Size(151, 47);
            buttonAdd_BSV.TabIndex = 3;
            buttonAdd_BSV.Text = "Добавить";
            buttonAdd_BSV.UseVisualStyleBackColor = false;
            buttonAdd_BSV.Click += buttonAdd_BSV_Click;
            // 
            // buttonSave_BSV
            // 
            buttonSave_BSV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSave_BSV.BackColor = SystemColors.ActiveCaption;
            buttonSave_BSV.FlatAppearance.BorderColor = Color.FromArgb(30, 43, 65);
            buttonSave_BSV.FlatAppearance.BorderSize = 2;
            buttonSave_BSV.FlatStyle = FlatStyle.Flat;
            buttonSave_BSV.Location = new Point(442, 10);
            buttonSave_BSV.Name = "buttonSave_BSV";
            buttonSave_BSV.Size = new Size(151, 47);
            buttonSave_BSV.TabIndex = 2;
            buttonSave_BSV.Text = "Сохранить файл";
            buttonSave_BSV.UseVisualStyleBackColor = false;
            buttonSave_BSV.Click += buttonSave_BSV_Click;
            // 
            // buttonOpen_BSV
            // 
            buttonOpen_BSV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonOpen_BSV.BackColor = SystemColors.ActiveCaption;
            buttonOpen_BSV.FlatAppearance.BorderColor = Color.FromArgb(30, 43, 65);
            buttonOpen_BSV.FlatAppearance.BorderSize = 2;
            buttonOpen_BSV.FlatStyle = FlatStyle.Flat;
            buttonOpen_BSV.Location = new Point(599, 10);
            buttonOpen_BSV.Name = "buttonOpen_BSV";
            buttonOpen_BSV.Size = new Size(151, 47);
            buttonOpen_BSV.TabIndex = 1;
            buttonOpen_BSV.Text = "Открыть файл";
            buttonOpen_BSV.UseVisualStyleBackColor = false;
            buttonOpen_BSV.Click += buttonOpen_BSV_Click;
            // 
            // labelPageTitle_BSV
            // 
            labelPageTitle_BSV.AutoSize = true;
            labelPageTitle_BSV.BackColor = Color.White;
            labelPageTitle_BSV.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPageTitle_BSV.ForeColor = Color.FromArgb(30, 43, 65);
            labelPageTitle_BSV.Location = new Point(6, 16);
            labelPageTitle_BSV.Name = "labelPageTitle_BSV";
            labelPageTitle_BSV.Size = new Size(159, 28);
            labelPageTitle_BSV.TabIndex = 0;
            labelPageTitle_BSV.Text = "Главная панель";
            // 
            // openFileDialog_BSV
            // 
            openFileDialog_BSV.FileName = "openFileDialog1";
            // 
            // FormMain_BSV
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(982, 603);
            Controls.Add(panelMain_BSV);
            Controls.Add(panelMenu_BSV);
            MinimumSize = new Size(1000, 600);
            Name = "FormMain_BSV";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Управление сетью магазинов";
            WindowState = FormWindowState.Maximized;
            panelMenu_BSV.ResumeLayout(false);
            panelMain_BSV.ResumeLayout(false);
            panelContent_BSV.ResumeLayout(false);
            tableLayoutDashboard_BSV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGrid_BSV).EndInit();
            panelTop_BSV.ResumeLayout(false);
            panelTop_BSV.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMenu_BSV;
        private Label labelAppName_BSV;
        private Button buttonDashboard_BSV;
        private Button buttonOwners_BSV;
        private Button buttonStores_BSV;
        private Button buttonSuppliers_BSV;
        private Button buttonAbout_BSV;
        private Panel panelMain_BSV;
        private Panel panelTop_BSV;
        private Label labelPageTitle_BSV;
        private Panel panelContent_BSV;
        private TableLayoutPanel tableLayoutDashboard_BSV;
        private DataGridView dataGrid_BSV;
        private Button buttonSave_BSV;
        private Button buttonOpen_BSV;
        private OpenFileDialog openFileDialog_BSV;
        private SaveFileDialog saveFileDialog_BSV;
        private Button buttonAdd_BSV;
    }
}
