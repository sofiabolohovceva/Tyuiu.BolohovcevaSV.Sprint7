namespace Tyuiu.BolohovcevaSV.Sprint7.Project.V2
{
    partial class FormAddSupplier_BSV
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
            labelSupplyCost_BSV = new Label();
            textBoxFullName_BSV = new TextBox();
            textBoxAddress_BSV = new TextBox();
            textBoxPhone_BSV = new TextBox();
            textBoxSupplyCost_BSV = new TextBox();
            buttonSaveSupplier_BSV = new Button();
            buttonCancelSupplier_BSV = new Button();
            SuspendLayout();
            // 
            // labelFullName_BSV
            // 
            labelFullName_BSV.AutoSize = true;
            labelFullName_BSV.Location = new Point(12, 18);
            labelFullName_BSV.Name = "labelFullName_BSV";
            labelFullName_BSV.Size = new Size(129, 20);
            labelFullName_BSV.TabIndex = 0;
            labelFullName_BSV.Text = "ФИО поставщика";
            // 
            // labelAddress_BSV
            // 
            labelAddress_BSV.AutoSize = true;
            labelAddress_BSV.Location = new Point(12, 63);
            labelAddress_BSV.Name = "labelAddress_BSV";
            labelAddress_BSV.Size = new Size(51, 20);
            labelAddress_BSV.TabIndex = 1;
            labelAddress_BSV.Text = "Адрес";
            // 
            // labelPhone_BSV
            // 
            labelPhone_BSV.AutoSize = true;
            labelPhone_BSV.Location = new Point(12, 113);
            labelPhone_BSV.Name = "labelPhone_BSV";
            labelPhone_BSV.Size = new Size(69, 20);
            labelPhone_BSV.TabIndex = 2;
            labelPhone_BSV.Text = "Телефон";
            // 
            // labelSupplyCost_BSV
            // 
            labelSupplyCost_BSV.AutoSize = true;
            labelSupplyCost_BSV.Location = new Point(12, 163);
            labelSupplyCost_BSV.Name = "labelSupplyCost_BSV";
            labelSupplyCost_BSV.Size = new Size(150, 20);
            labelSupplyCost_BSV.TabIndex = 3;
            labelSupplyCost_BSV.Text = "Стоимость поставки";
            // 
            // textBoxFullName_BSV
            // 
            textBoxFullName_BSV.Location = new Point(193, 15);
            textBoxFullName_BSV.Name = "textBoxFullName_BSV";
            textBoxFullName_BSV.Size = new Size(125, 27);
            textBoxFullName_BSV.TabIndex = 4;
            // 
            // textBoxAddress_BSV
            // 
            textBoxAddress_BSV.Location = new Point(193, 60);
            textBoxAddress_BSV.Name = "textBoxAddress_BSV";
            textBoxAddress_BSV.Size = new Size(125, 27);
            textBoxAddress_BSV.TabIndex = 5;
            // 
            // textBoxPhone_BSV
            // 
            textBoxPhone_BSV.Location = new Point(193, 110);
            textBoxPhone_BSV.Name = "textBoxPhone_BSV";
            textBoxPhone_BSV.Size = new Size(125, 27);
            textBoxPhone_BSV.TabIndex = 6;
            // 
            // textBoxSupplyCost_BSV
            // 
            textBoxSupplyCost_BSV.Location = new Point(193, 160);
            textBoxSupplyCost_BSV.Name = "textBoxSupplyCost_BSV";
            textBoxSupplyCost_BSV.Size = new Size(125, 27);
            textBoxSupplyCost_BSV.TabIndex = 7;
            // 
            // buttonSaveSupplier_BSV
            // 
            buttonSaveSupplier_BSV.Location = new Point(12, 224);
            buttonSaveSupplier_BSV.Name = "buttonSaveSupplier_BSV";
            buttonSaveSupplier_BSV.Size = new Size(94, 29);
            buttonSaveSupplier_BSV.TabIndex = 8;
            buttonSaveSupplier_BSV.Text = "Добавить";
            buttonSaveSupplier_BSV.UseVisualStyleBackColor = true;
            buttonSaveSupplier_BSV.Click += buttonSaveSupplier_BSV_Click;
            // 
            // buttonCancelSupplier_BSV
            // 
            buttonCancelSupplier_BSV.Location = new Point(153, 224);
            buttonCancelSupplier_BSV.Name = "buttonCancelSupplier_BSV";
            buttonCancelSupplier_BSV.Size = new Size(94, 29);
            buttonCancelSupplier_BSV.TabIndex = 9;
            buttonCancelSupplier_BSV.Text = "Отмена";
            buttonCancelSupplier_BSV.UseVisualStyleBackColor = true;
            buttonCancelSupplier_BSV.Click += buttonCancelSupplier_BSV_Click;
            // 
            // FormAddSupplier_BSV
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(356, 297);
            Controls.Add(buttonCancelSupplier_BSV);
            Controls.Add(buttonSaveSupplier_BSV);
            Controls.Add(textBoxSupplyCost_BSV);
            Controls.Add(textBoxPhone_BSV);
            Controls.Add(textBoxAddress_BSV);
            Controls.Add(textBoxFullName_BSV);
            Controls.Add(labelSupplyCost_BSV);
            Controls.Add(labelPhone_BSV);
            Controls.Add(labelAddress_BSV);
            Controls.Add(labelFullName_BSV);
            Name = "FormAddSupplier_BSV";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Добавление поставщика";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelFullName_BSV;
        private Label labelAddress_BSV;
        private Label labelPhone_BSV;
        private Label labelSupplyCost_BSV;
        private TextBox textBoxFullName_BSV;
        private TextBox textBoxAddress_BSV;
        private TextBox textBoxPhone_BSV;
        private TextBox textBoxSupplyCost_BSV;
        private Button buttonSaveSupplier_BSV;
        private Button buttonCancelSupplier_BSV;
    }
}