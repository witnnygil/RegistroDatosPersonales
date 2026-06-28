namespace RegistroDatosPersonales
{
    partial class FrmPersonRecord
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
            GbSex = new GroupBox();
            RbMasculine = new RadioButton();
            RbFemenine = new RadioButton();
            label1 = new Label();
            LblFirstName = new Label();
            TxtFirstName = new TextBox();
            LblLastName = new Label();
            TxtLastName = new TextBox();
            LblAge = new Label();
            TxtAge = new TextBox();
            LblIdentificationNumber = new Label();
            TxtIdentificationNumber = new TextBox();
            LblCivilStatus = new Label();
            CbCivilStatus = new ComboBox();
            BtnSave = new Button();
            BtnCancel = new Button();
            GbSex.SuspendLayout();
            SuspendLayout();
            // 
            // GbSex
            // 
            GbSex.Controls.Add(RbMasculine);
            GbSex.Controls.Add(RbFemenine);
            GbSex.Location = new Point(12, 71);
            GbSex.Name = "GbSex";
            GbSex.Size = new Size(174, 54);
            GbSex.TabIndex = 0;
            GbSex.TabStop = false;
            GbSex.Text = "Sexo";
            // 
            // RbMasculine
            // 
            RbMasculine.AutoSize = true;
            RbMasculine.Location = new Point(90, 22);
            RbMasculine.Name = "RbMasculine";
            RbMasculine.Size = new Size(80, 19);
            RbMasculine.TabIndex = 1;
            RbMasculine.TabStop = true;
            RbMasculine.Text = "Masculino";
            RbMasculine.UseVisualStyleBackColor = true;
            // 
            // RbFemenine
            // 
            RbFemenine.AutoSize = true;
            RbFemenine.Location = new Point(6, 22);
            RbFemenine.Name = "RbFemenine";
            RbFemenine.Size = new Size(78, 19);
            RbFemenine.TabIndex = 0;
            RbFemenine.TabStop = true;
            RbFemenine.Text = "Femenino";
            RbFemenine.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(403, 41);
            label1.TabIndex = 1;
            label1.Text = "Registro de Datos Personales";
            // 
            // LblFirstName
            // 
            LblFirstName.AutoSize = true;
            LblFirstName.Location = new Point(13, 143);
            LblFirstName.Name = "LblFirstName";
            LblFirstName.Size = new Size(51, 15);
            LblFirstName.TabIndex = 2;
            LblFirstName.Text = "Nombre";
            // 
            // TxtFirstName
            // 
            TxtFirstName.Location = new Point(12, 161);
            TxtFirstName.Name = "TxtFirstName";
            TxtFirstName.Size = new Size(160, 23);
            TxtFirstName.TabIndex = 3;
            // 
            // LblLastName
            // 
            LblLastName.AutoSize = true;
            LblLastName.Location = new Point(187, 143);
            LblLastName.Name = "LblLastName";
            LblLastName.Size = new Size(51, 15);
            LblLastName.TabIndex = 4;
            LblLastName.Text = "Apellido";
            // 
            // TxtLastName
            // 
            TxtLastName.Location = new Point(187, 161);
            TxtLastName.Name = "TxtLastName";
            TxtLastName.Size = new Size(160, 23);
            TxtLastName.TabIndex = 5;
            // 
            // LblAge
            // 
            LblAge.AutoSize = true;
            LblAge.Location = new Point(12, 204);
            LblAge.Name = "LblAge";
            LblAge.Size = new Size(33, 15);
            LblAge.TabIndex = 6;
            LblAge.Text = "Edad";
            // 
            // TxtAge
            // 
            TxtAge.Location = new Point(12, 222);
            TxtAge.Name = "TxtAge";
            TxtAge.Size = new Size(67, 23);
            TxtAge.TabIndex = 7;
            // 
            // LblIdentificationNumber
            // 
            LblIdentificationNumber.AutoSize = true;
            LblIdentificationNumber.Location = new Point(90, 204);
            LblIdentificationNumber.Name = "LblIdentificationNumber";
            LblIdentificationNumber.Size = new Size(44, 15);
            LblIdentificationNumber.TabIndex = 8;
            LblIdentificationNumber.Text = "Cédula";
            // 
            // TxtIdentificationNumber
            // 
            TxtIdentificationNumber.Location = new Point(90, 222);
            TxtIdentificationNumber.Name = "TxtIdentificationNumber";
            TxtIdentificationNumber.Size = new Size(257, 23);
            TxtIdentificationNumber.TabIndex = 9;
            // 
            // LblCivilStatus
            // 
            LblCivilStatus.AutoSize = true;
            LblCivilStatus.Location = new Point(12, 260);
            LblCivilStatus.Name = "LblCivilStatus";
            LblCivilStatus.Size = new Size(66, 15);
            LblCivilStatus.TabIndex = 10;
            LblCivilStatus.Text = "Estado civil";
            // 
            // CbCivilStatus
            // 
            CbCivilStatus.FormattingEnabled = true;
            CbCivilStatus.Items.AddRange(new object[] { "Soltero", "Casado", "Unión libre", "Divorciado", "Viudo", "Prefiero no decir" });
            CbCivilStatus.Location = new Point(13, 288);
            CbCivilStatus.Name = "CbCivilStatus";
            CbCivilStatus.Size = new Size(134, 23);
            CbCivilStatus.TabIndex = 11;
            // 
            // BtnSave
            // 
            BtnSave.Location = new Point(13, 329);
            BtnSave.Name = "BtnSave";
            BtnSave.Size = new Size(75, 23);
            BtnSave.TabIndex = 12;
            BtnSave.Text = "Guardar";
            BtnSave.UseVisualStyleBackColor = true;
            BtnSave.Click += BtnSave_Click;
            // 
            // BtnCancel
            // 
            BtnCancel.Location = new Point(94, 329);
            BtnCancel.Name = "BtnCancel";
            BtnCancel.Size = new Size(75, 23);
            BtnCancel.TabIndex = 13;
            BtnCancel.Text = "Cancelar";
            BtnCancel.UseVisualStyleBackColor = true;
            BtnCancel.Click += BtnCancel_Click;
            // 
            // FrmPersonRecord
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(422, 371);
            Controls.Add(BtnCancel);
            Controls.Add(BtnSave);
            Controls.Add(CbCivilStatus);
            Controls.Add(LblCivilStatus);
            Controls.Add(TxtIdentificationNumber);
            Controls.Add(LblIdentificationNumber);
            Controls.Add(TxtAge);
            Controls.Add(LblAge);
            Controls.Add(TxtLastName);
            Controls.Add(LblLastName);
            Controls.Add(TxtFirstName);
            Controls.Add(LblFirstName);
            Controls.Add(label1);
            Controls.Add(GbSex);
            MaximumSize = new Size(438, 410);
            Name = "FrmPersonRecord";
            Text = "Registros Datos Personales";
            Load += FrmPersonRecord_Load;
            GbSex.ResumeLayout(false);
            GbSex.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox GbSex;
        private RadioButton RbFemenine;
        private RadioButton RbMasculine;
        private Label label1;
        private Label LblFirstName;
        private TextBox TxtFirstName;
        private Label LblLastName;
        private TextBox TxtLastName;
        private Label LblAge;
        private TextBox TxtAge;
        private Label LblIdentificationNumber;
        private TextBox TxtIdentificationNumber;
        private Label LblCivilStatus;
        private ComboBox CbCivilStatus;
        private Button BtnSave;
        private Button BtnCancel;
    }
}
