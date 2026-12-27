namespace HRManagementSystem.Forms
{
    partial class ContractEditForm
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
            this.lblEmployee = new System.Windows.Forms.Label();
            this.lblNumber = new System.Windows.Forms.Label();
            this.lblConclusionDate = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.cmbEmployee = new System.Windows.Forms.ComboBox();
            this.txtNumber = new System.Windows.Forms.TextBox();
            this.dtpConclusionDate = new System.Windows.Forms.DateTimePicker();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.chkNoEndDate = new System.Windows.Forms.CheckBox();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.txtBasis = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblEmployee
            // 
            this.lblEmployee.AutoSize = true;
            this.lblEmployee.Location = new System.Drawing.Point(52, 34);
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.Size = new System.Drawing.Size(78, 16);
            this.lblEmployee.TabIndex = 0;
            this.lblEmployee.Text = "Сотрудник";
            // 
            // lblNumber
            // 
            this.lblNumber.AutoSize = true;
            this.lblNumber.Location = new System.Drawing.Point(52, 87);
            this.lblNumber.Name = "lblNumber";
            this.lblNumber.Size = new System.Drawing.Size(107, 16);
            this.lblNumber.TabIndex = 2;
            this.lblNumber.Text = "Номер договра";
            // 
            // lblConclusionDate
            // 
            this.lblConclusionDate.AutoSize = true;
            this.lblConclusionDate.Location = new System.Drawing.Point(52, 133);
            this.lblConclusionDate.Name = "lblConclusionDate";
            this.lblConclusionDate.Size = new System.Drawing.Size(122, 16);
            this.lblConclusionDate.TabIndex = 3;
            this.lblConclusionDate.Text = "Дата заключения";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(52, 376);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(163, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "\tОснование заключения";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(52, 313);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(97, 16);
            this.lblType.TabIndex = 5;
            this.lblType.Text = "Тип договора";
            // 
            // lblEndDate
            // 
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Location = new System.Drawing.Point(52, 253);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new System.Drawing.Size(112, 16);
            this.lblEndDate.TabIndex = 6;
            this.lblEndDate.Text = "Дата окончания";
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Location = new System.Drawing.Point(52, 195);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(90, 16);
            this.lblStartDate.TabIndex = 7;
            this.lblStartDate.Text = "Дата начала";
            this.lblStartDate.Click += new System.EventHandler(this.lblStartDate_Click);
            // 
            // cmbEmployee
            // 
            this.cmbEmployee.FormattingEnabled = true;
            this.cmbEmployee.Location = new System.Drawing.Point(189, 26);
            this.cmbEmployee.Name = "cmbEmployee";
            this.cmbEmployee.Size = new System.Drawing.Size(203, 24);
            this.cmbEmployee.TabIndex = 8;
            this.cmbEmployee.Text = "Выбор сотрудника";
            // 
            // txtNumber
            // 
            this.txtNumber.Location = new System.Drawing.Point(189, 81);
            this.txtNumber.Name = "txtNumber";
            this.txtNumber.Size = new System.Drawing.Size(203, 22);
            this.txtNumber.TabIndex = 9;
            this.txtNumber.Text = "Номер договора";
            // 
            // dtpConclusionDate
            // 
            this.dtpConclusionDate.Location = new System.Drawing.Point(189, 133);
            this.dtpConclusionDate.Name = "dtpConclusionDate";
            this.dtpConclusionDate.Size = new System.Drawing.Size(200, 22);
            this.dtpConclusionDate.TabIndex = 10;
            this.dtpConclusionDate.ValueChanged += new System.EventHandler(this.dtpConclusionDate_ValueChanged);
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Location = new System.Drawing.Point(189, 195);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(200, 22);
            this.dtpStartDate.TabIndex = 11;
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Location = new System.Drawing.Point(192, 253);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(200, 22);
            this.dtpEndDate.TabIndex = 12;
            // 
            // chkNoEndDate
            // 
            this.chkNoEndDate.AutoSize = true;
            this.chkNoEndDate.Location = new System.Drawing.Point(55, 480);
            this.chkNoEndDate.Name = "chkNoEndDate";
            this.chkNoEndDate.Size = new System.Drawing.Size(166, 20);
            this.chkNoEndDate.TabIndex = 13;
            this.chkNoEndDate.Text = "Бессрочный договор";
            this.chkNoEndDate.UseVisualStyleBackColor = true;
            // 
            // cmbType
            // 
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Location = new System.Drawing.Point(192, 310);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(200, 24);
            this.cmbType.TabIndex = 14;
            this.cmbType.Text = "Тип договора";
            // 
            // txtBasis
            // 
            this.txtBasis.Location = new System.Drawing.Point(235, 370);
            this.txtBasis.Name = "txtBasis";
            this.txtBasis.Size = new System.Drawing.Size(157, 22);
            this.txtBasis.TabIndex = 15;
            this.txtBasis.Text = "Основание";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(52, 435);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(53, 16);
            this.lblStatus.TabIndex = 16;
            this.lblStatus.Text = "Статус";
            this.lblStatus.Click += new System.EventHandler(this.label2_Click);
            // 
            // cmbStatus
            // 
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(189, 427);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(203, 24);
            this.cmbStatus.TabIndex = 17;
            this.cmbStatus.Text = "Статус";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(42, 553);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(107, 38);
            this.btnSave.TabIndex = 18;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(283, 553);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(109, 38);
            this.btnCancel.TabIndex = 19;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // ContractEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(732, 603);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.txtBasis);
            this.Controls.Add(this.cmbType);
            this.Controls.Add(this.chkNoEndDate);
            this.Controls.Add(this.dtpEndDate);
            this.Controls.Add(this.dtpStartDate);
            this.Controls.Add(this.dtpConclusionDate);
            this.Controls.Add(this.txtNumber);
            this.Controls.Add(this.cmbEmployee);
            this.Controls.Add(this.lblStartDate);
            this.Controls.Add(this.lblEndDate);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblConclusionDate);
            this.Controls.Add(this.lblNumber);
            this.Controls.Add(this.lblEmployee);
            this.MinimumSize = new System.Drawing.Size(750, 650);
            this.Name = "ContractEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Добавление трудового договора";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblEmployee;
        private System.Windows.Forms.Label lblNumber;
        private System.Windows.Forms.Label lblConclusionDate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.ComboBox cmbEmployee;
        private System.Windows.Forms.TextBox txtNumber;
        private System.Windows.Forms.DateTimePicker dtpConclusionDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.CheckBox chkNoEndDate;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.TextBox txtBasis;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}