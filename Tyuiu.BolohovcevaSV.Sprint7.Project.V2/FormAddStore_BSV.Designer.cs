namespace Tyuiu.BolohovcevaSV.Sprint7.Project.V2
{
    partial class FormAddStore_BSV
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
            labelName_BSV = new Label();
            labelAddress_BSV = new Label();
            labelOwner_BSV = new Label();
            labelPhone_BSV = new Label();
            labelRevenue_BSV = new Label();
            textBoxName_BSV = new TextBox();
            textBoxAddress_BSV = new TextBox();
            textBoxOwner_BSV = new TextBox();
            textBoxPhone_BSV = new TextBox();
            textBoxRevenue_BSV = new TextBox();
            buttonCancelStore_BSV = new Button();
            buttonSaveStore_BSV = new Button();
            SuspendLayout();
            // 
            // labelName_BSV
            // 
            labelName_BSV.AutoSize = true;
            labelName_BSV.Location = new Point(12, 9);
            labelName_BSV.Name = "labelName_BSV";
            labelName_BSV.Size = new Size(147, 20);
            labelName_BSV.TabIndex = 0;
            labelName_BSV.Text = "Название магазина";
            // 
            // labelAddress_BSV
            // 
            labelAddress_BSV.AutoSize = true;
            labelAddress_BSV.Location = new Point(12, 53);
            labelAddress_BSV.Name = "labelAddress_BSV";
            labelAddress_BSV.Size = new Size(51, 20);
            labelAddress_BSV.TabIndex = 1;
            labelAddress_BSV.Text = "Адрес";
            // 
            // labelOwner_BSV
            // 
            labelOwner_BSV.AutoSize = true;
            labelOwner_BSV.Location = new Point(12, 99);
            labelOwner_BSV.Name = "labelOwner_BSV";
            labelOwner_BSV.Size = new Size(75, 20);
            labelOwner_BSV.TabIndex = 2;
            labelOwner_BSV.Text = "Владелец";
            // 
            // labelPhone_BSV
            // 
            labelPhone_BSV.AutoSize = true;
            labelPhone_BSV.Location = new Point(12, 142);
            labelPhone_BSV.Name = "labelPhone_BSV";
            labelPhone_BSV.Size = new Size(69, 20);
            labelPhone_BSV.TabIndex = 3;
            labelPhone_BSV.Text = "Телефон";
            // 
            // labelRevenue_BSV
            // 
            labelRevenue_BSV.AutoSize = true;
            labelRevenue_BSV.Location = new Point(12, 184);
            labelRevenue_BSV.Name = "labelRevenue_BSV";
            labelRevenue_BSV.Size = new Size(68, 20);
            labelRevenue_BSV.TabIndex = 4;
            labelRevenue_BSV.Text = "Выручка";
            // 
            // textBoxName_BSV
            // 
            textBoxName_BSV.Location = new Point(199, 9);
            textBoxName_BSV.Name = "textBoxName_BSV";
            textBoxName_BSV.Size = new Size(125, 27);
            textBoxName_BSV.TabIndex = 5;
            // 
            // textBoxAddress_BSV
            // 
            textBoxAddress_BSV.Location = new Point(199, 50);
            textBoxAddress_BSV.Name = "textBoxAddress_BSV";
            textBoxAddress_BSV.Size = new Size(125, 27);
            textBoxAddress_BSV.TabIndex = 6;
            // 
            // textBoxOwner_BSV
            // 
            textBoxOwner_BSV.Location = new Point(199, 96);
            textBoxOwner_BSV.Name = "textBoxOwner_BSV";
            textBoxOwner_BSV.Size = new Size(125, 27);
            textBoxOwner_BSV.TabIndex = 7;
            // 
            // textBoxPhone_BSV
            // 
            textBoxPhone_BSV.Location = new Point(199, 135);
            textBoxPhone_BSV.Name = "textBoxPhone_BSV";
            textBoxPhone_BSV.Size = new Size(125, 27);
            textBoxPhone_BSV.TabIndex = 8;
            // 
            // textBoxRevenue_BSV
            // 
            textBoxRevenue_BSV.Location = new Point(199, 184);
            textBoxRevenue_BSV.Name = "textBoxRevenue_BSV";
            textBoxRevenue_BSV.Size = new Size(125, 27);
            textBoxRevenue_BSV.TabIndex = 9;
            // 
            // buttonCancelStore_BSV
            // 
            buttonCancelStore_BSV.Location = new Point(127, 254);
            buttonCancelStore_BSV.Name = "buttonCancelStore_BSV";
            buttonCancelStore_BSV.Size = new Size(94, 29);
            buttonCancelStore_BSV.TabIndex = 10;
            buttonCancelStore_BSV.Text = "Отмена";
            buttonCancelStore_BSV.UseVisualStyleBackColor = true;
            buttonCancelStore_BSV.Click += buttonCancelStore_BSV_Click;
            // 
            // buttonSaveStore_BSV
            // 
            buttonSaveStore_BSV.Location = new Point(12, 254);
            buttonSaveStore_BSV.Name = "buttonSaveStore_BSV";
            buttonSaveStore_BSV.Size = new Size(94, 29);
            buttonSaveStore_BSV.TabIndex = 11;
            buttonSaveStore_BSV.Text = "Добавить";
            buttonSaveStore_BSV.UseVisualStyleBackColor = true;
            buttonSaveStore_BSV.Click += buttonSaveStore_BSV_Click;
            // 
            // FormAddStore_BSV
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(364, 303);
            Controls.Add(buttonSaveStore_BSV);
            Controls.Add(buttonCancelStore_BSV);
            Controls.Add(textBoxRevenue_BSV);
            Controls.Add(textBoxPhone_BSV);
            Controls.Add(textBoxOwner_BSV);
            Controls.Add(textBoxAddress_BSV);
            Controls.Add(textBoxName_BSV);
            Controls.Add(labelRevenue_BSV);
            Controls.Add(labelPhone_BSV);
            Controls.Add(labelOwner_BSV);
            Controls.Add(labelAddress_BSV);
            Controls.Add(labelName_BSV);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormAddStore_BSV";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Добавление магазина";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelName_BSV;
        private Label labelAddress_BSV;
        private Label labelOwner_BSV;
        private Label labelPhone_BSV;
        private Label labelRevenue_BSV;
        private TextBox textBoxName_BSV;
        private TextBox textBoxAddress_BSV;
        private TextBox textBoxOwner_BSV;
        private TextBox textBoxPhone_BSV;
        private TextBox textBoxRevenue_BSV;
        private Button buttonCancelStore_BSV;
        private Button buttonSaveStore_BSV;
    }
}