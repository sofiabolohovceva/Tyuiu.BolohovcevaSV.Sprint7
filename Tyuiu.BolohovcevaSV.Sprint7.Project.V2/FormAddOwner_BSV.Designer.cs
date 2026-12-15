namespace Tyuiu.BolohovcevaSV.Sprint7.Project.V2
{
    partial class FormAddOwner_BSV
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
            labelFullName_BSV = new Label();
            labelAddress_BSV = new Label();
            labelPhone_BSV = new Label();
            labelCapital_BSV = new Label();
            textBoxFullName_BSV = new TextBox();
            textBoxAddress_BSV = new TextBox();
            textBoxPhone_BSV = new TextBox();
            textBoxCapital_BSV = new TextBox();
            buttonSaveOwner_BSV = new Button();
            buttonCancelOwner_BSV = new Button();
            SuspendLayout();
            // 
            // labelFullName_BSV
            // 
            labelFullName_BSV.AutoSize = true;
            labelFullName_BSV.Location = new Point(12, 18);
            labelFullName_BSV.Name = "labelFullName_BSV";
            labelFullName_BSV.Size = new Size(119, 20);
            labelFullName_BSV.TabIndex = 0;
            labelFullName_BSV.Text = "ФИО владельца";
            // 
            // labelAddress_BSV
            // 
            labelAddress_BSV.AutoSize = true;
            labelAddress_BSV.Location = new Point(12, 64);
            labelAddress_BSV.Name = "labelAddress_BSV";
            labelAddress_BSV.Size = new Size(51, 20);
            labelAddress_BSV.TabIndex = 1;
            labelAddress_BSV.Text = "Адрес";
            // 
            // labelPhone_BSV
            // 
            labelPhone_BSV.AutoSize = true;
            labelPhone_BSV.Location = new Point(12, 106);
            labelPhone_BSV.Name = "labelPhone_BSV";
            labelPhone_BSV.Size = new Size(69, 20);
            labelPhone_BSV.TabIndex = 2;
            labelPhone_BSV.Text = "Телефон";
            // 
            // labelCapital_BSV
            // 
            labelCapital_BSV.AutoSize = true;
            labelCapital_BSV.Location = new Point(12, 149);
            labelCapital_BSV.Name = "labelCapital_BSV";
            labelCapital_BSV.Size = new Size(66, 20);
            labelCapital_BSV.TabIndex = 3;
            labelCapital_BSV.Text = "Капитал";
            // 
            // textBoxFullName_BSV
            // 
            textBoxFullName_BSV.Location = new Point(187, 15);
            textBoxFullName_BSV.Name = "textBoxFullName_BSV";
            textBoxFullName_BSV.Size = new Size(125, 27);
            textBoxFullName_BSV.TabIndex = 4;
            // 
            // textBoxAddress_BSV
            // 
            textBoxAddress_BSV.Location = new Point(187, 61);
            textBoxAddress_BSV.Name = "textBoxAddress_BSV";
            textBoxAddress_BSV.Size = new Size(125, 27);
            textBoxAddress_BSV.TabIndex = 5;
            // 
            // textBoxPhone_BSV
            // 
            textBoxPhone_BSV.Location = new Point(187, 103);
            textBoxPhone_BSV.Name = "textBoxPhone_BSV";
            textBoxPhone_BSV.Size = new Size(125, 27);
            textBoxPhone_BSV.TabIndex = 6;
            // 
            // textBoxCapital_BSV
            // 
            textBoxCapital_BSV.Location = new Point(187, 146);
            textBoxCapital_BSV.Name = "textBoxCapital_BSV";
            textBoxCapital_BSV.Size = new Size(125, 27);
            textBoxCapital_BSV.TabIndex = 7;
            // 
            // buttonSaveOwner_BSV
            // 
            buttonSaveOwner_BSV.Location = new Point(12, 214);
            buttonSaveOwner_BSV.Name = "buttonSaveOwner_BSV";
            buttonSaveOwner_BSV.Size = new Size(94, 29);
            buttonSaveOwner_BSV.TabIndex = 8;
            buttonSaveOwner_BSV.Text = "Добавить";
            buttonSaveOwner_BSV.UseVisualStyleBackColor = true;
            buttonSaveOwner_BSV.Click += buttonSaveOwner_BSV_Click;
            // 
            // buttonCancelOwner_BSV
            // 
            buttonCancelOwner_BSV.Location = new Point(151, 214);
            buttonCancelOwner_BSV.Name = "buttonCancelOwner_BSV";
            buttonCancelOwner_BSV.Size = new Size(94, 29);
            buttonCancelOwner_BSV.TabIndex = 9;
            buttonCancelOwner_BSV.Text = "Отмена";
            buttonCancelOwner_BSV.UseVisualStyleBackColor = true;
            buttonCancelOwner_BSV.Click += buttonCancelOwner_BSV_Click;
            // 
            // FormAddOwner_BSV
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(339, 292);
            Controls.Add(buttonCancelOwner_BSV);
            Controls.Add(buttonSaveOwner_BSV);
            Controls.Add(textBoxCapital_BSV);
            Controls.Add(textBoxPhone_BSV);
            Controls.Add(textBoxAddress_BSV);
            Controls.Add(textBoxFullName_BSV);
            Controls.Add(labelCapital_BSV);
            Controls.Add(labelPhone_BSV);
            Controls.Add(labelAddress_BSV);
            Controls.Add(labelFullName_BSV);
            Name = "FormAddOwner_BSV";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Добавление владельца";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelFullName_BSV;
        private Label labelAddress_BSV;
        private Label labelPhone_BSV;
        private Label labelCapital_BSV;
        private TextBox textBoxFullName_BSV;
        private TextBox textBoxAddress_BSV;
        private TextBox textBoxPhone_BSV;
        private TextBox textBoxCapital_BSV;
        private Button buttonSaveOwner_BSV;
        private Button buttonCancelOwner_BSV;
    }
}