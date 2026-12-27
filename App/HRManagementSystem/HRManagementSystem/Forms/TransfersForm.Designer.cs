namespace HRManagementSystem.Forms
{
    partial class TransfersForm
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
            this.lblPosition = new System.Windows.Forms.Label();
            this.lblTransferDate = new System.Windows.Forms.Label();
            this.lblRate = new System.Windows.Forms.Label();
            this.lblOrderNumber = new System.Windows.Forms.Label();
            this.lblOrderDate = new System.Windows.Forms.Label();
            this.lblBasis = new System.Windows.Forms.Label();
            this.lblComment = new System.Windows.Forms.Label();
            this.cmbEmployee = new System.Windows.Forms.ComboBox();
            this.cmbPosition = new System.Windows.Forms.ComboBox();
            this.dtpTransferDate = new System.Windows.Forms.DateTimePicker();
            this.numRate = new System.Windows.Forms.NumericUpDown();
            this.txtOrderNumber = new System.Windows.Forms.TextBox();
            this.dtpOrderDate = new System.Windows.Forms.DateTimePicker();
            this.txtBasis = new System.Windows.Forms.TextBox();
            this.txtComment = new System.Windows.Forms.TextBox();
            this.btnTransfer = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numRate)).BeginInit();
            this.SuspendLayout();
            // 
            // lblEmployee
            // 
            this.lblEmployee.AutoSize = true;
            this.lblEmployee.Location = new System.Drawing.Point(12, 26);
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.Size = new System.Drawing.Size(78, 16);
            this.lblEmployee.TabIndex = 1;
            this.lblEmployee.Text = "Сотрудник";
            // 
            // lblPosition
            // 
            this.lblPosition.AutoSize = true;
            this.lblPosition.Location = new System.Drawing.Point(12, 75);
            this.lblPosition.Name = "lblPosition";
            this.lblPosition.Size = new System.Drawing.Size(163, 16);
            this.lblPosition.TabIndex = 2;
            this.lblPosition.Text = "Новая штатная позиция";
            // 
            // lblTransferDate
            // 
            this.lblTransferDate.AutoSize = true;
            this.lblTransferDate.Location = new System.Drawing.Point(12, 128);
            this.lblTransferDate.Name = "lblTransferDate";
            this.lblTransferDate.Size = new System.Drawing.Size(106, 16);
            this.lblTransferDate.TabIndex = 3;
            this.lblTransferDate.Text = "Дата перевода";
            // 
            // lblRate
            // 
            this.lblRate.AutoSize = true;
            this.lblRate.Location = new System.Drawing.Point(12, 187);
            this.lblRate.Name = "lblRate";
            this.lblRate.Size = new System.Drawing.Size(105, 16);
            this.lblRate.TabIndex = 4;
            this.lblRate.Text = "Размер ставки";
            // 
            // lblOrderNumber
            // 
            this.lblOrderNumber.AutoSize = true;
            this.lblOrderNumber.Location = new System.Drawing.Point(12, 245);
            this.lblOrderNumber.Name = "lblOrderNumber";
            this.lblOrderNumber.Size = new System.Drawing.Size(108, 16);
            this.lblOrderNumber.TabIndex = 5;
            this.lblOrderNumber.Text = "Номер приказа";
            // 
            // lblOrderDate
            // 
            this.lblOrderDate.AutoSize = true;
            this.lblOrderDate.Location = new System.Drawing.Point(423, 26);
            this.lblOrderDate.Name = "lblOrderDate";
            this.lblOrderDate.Size = new System.Drawing.Size(97, 16);
            this.lblOrderDate.TabIndex = 6;
            this.lblOrderDate.Text = "Дата приказа";
            // 
            // lblBasis
            // 
            this.lblBasis.AutoSize = true;
            this.lblBasis.Location = new System.Drawing.Point(423, 99);
            this.lblBasis.Name = "lblBasis";
            this.lblBasis.Size = new System.Drawing.Size(80, 16);
            this.lblBasis.TabIndex = 7;
            this.lblBasis.Text = "Основание";
            // 
            // lblComment
            // 
            this.lblComment.AutoSize = true;
            this.lblComment.Location = new System.Drawing.Point(423, 172);
            this.lblComment.Name = "lblComment";
            this.lblComment.Size = new System.Drawing.Size(96, 16);
            this.lblComment.TabIndex = 8;
            this.lblComment.Text = "Комментарий";
            // 
            // cmbEmployee
            // 
            this.cmbEmployee.FormattingEnabled = true;
            this.cmbEmployee.Location = new System.Drawing.Point(181, 24);
            this.cmbEmployee.Name = "cmbEmployee";
            this.cmbEmployee.Size = new System.Drawing.Size(200, 24);
            this.cmbEmployee.TabIndex = 9;
            // 
            // cmbPosition
            // 
            this.cmbPosition.FormattingEnabled = true;
            this.cmbPosition.Location = new System.Drawing.Point(181, 72);
            this.cmbPosition.Name = "cmbPosition";
            this.cmbPosition.Size = new System.Drawing.Size(200, 24);
            this.cmbPosition.TabIndex = 10;
            // 
            // dtpTransferDate
            // 
            this.dtpTransferDate.Location = new System.Drawing.Point(181, 128);
            this.dtpTransferDate.Name = "dtpTransferDate";
            this.dtpTransferDate.Size = new System.Drawing.Size(200, 22);
            this.dtpTransferDate.TabIndex = 11;
            // 
            // numRate
            // 
            this.numRate.Location = new System.Drawing.Point(181, 181);
            this.numRate.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numRate.Name = "numRate";
            this.numRate.Size = new System.Drawing.Size(200, 22);
            this.numRate.TabIndex = 12;
            this.numRate.Value = new decimal(new int[] {
            100,
            0,
            0,
            131072});
            // 
            // txtOrderNumber
            // 
            this.txtOrderNumber.Location = new System.Drawing.Point(181, 245);
            this.txtOrderNumber.Name = "txtOrderNumber";
            this.txtOrderNumber.Size = new System.Drawing.Size(199, 22);
            this.txtOrderNumber.TabIndex = 13;
            // 
            // dtpOrderDate
            // 
            this.dtpOrderDate.Location = new System.Drawing.Point(566, 26);
            this.dtpOrderDate.Name = "dtpOrderDate";
            this.dtpOrderDate.Size = new System.Drawing.Size(200, 22);
            this.dtpOrderDate.TabIndex = 14;
            // 
            // txtBasis
            // 
            this.txtBasis.Location = new System.Drawing.Point(566, 93);
            this.txtBasis.Name = "txtBasis";
            this.txtBasis.Size = new System.Drawing.Size(200, 22);
            this.txtBasis.TabIndex = 15;
            // 
            // txtComment
            // 
            this.txtComment.Location = new System.Drawing.Point(566, 166);
            this.txtComment.Name = "txtComment";
            this.txtComment.Size = new System.Drawing.Size(200, 22);
            this.txtComment.TabIndex = 16;
            // 
            // btnTransfer
            // 
            this.btnTransfer.Location = new System.Drawing.Point(12, 352);
            this.btnTransfer.Name = "btnTransfer";
            this.btnTransfer.Size = new System.Drawing.Size(163, 35);
            this.btnTransfer.TabIndex = 17;
            this.btnTransfer.Text = "Оформить перевод";
            this.btnTransfer.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(569, 342);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(197, 35);
            this.btnCancel.TabIndex = 18;
            this.btnCancel.Text = "Закрыть";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // TransfersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnTransfer);
            this.Controls.Add(this.txtComment);
            this.Controls.Add(this.txtBasis);
            this.Controls.Add(this.dtpOrderDate);
            this.Controls.Add(this.txtOrderNumber);
            this.Controls.Add(this.numRate);
            this.Controls.Add(this.dtpTransferDate);
            this.Controls.Add(this.cmbPosition);
            this.Controls.Add(this.cmbEmployee);
            this.Controls.Add(this.lblComment);
            this.Controls.Add(this.lblBasis);
            this.Controls.Add(this.lblOrderDate);
            this.Controls.Add(this.lblOrderNumber);
            this.Controls.Add(this.lblRate);
            this.Controls.Add(this.lblTransferDate);
            this.Controls.Add(this.lblPosition);
            this.Controls.Add(this.lblEmployee);
            this.Name = "TransfersForm";
            this.Text = "Кадровый перевод сотрудника";
            ((System.ComponentModel.ISupportInitialize)(this.numRate)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblEmployee;
        private System.Windows.Forms.Label lblPosition;
        private System.Windows.Forms.Label lblTransferDate;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.Label lblOrderNumber;
        private System.Windows.Forms.Label lblOrderDate;
        private System.Windows.Forms.Label lblBasis;
        private System.Windows.Forms.Label lblComment;
        private System.Windows.Forms.ComboBox cmbEmployee;
        private System.Windows.Forms.ComboBox cmbPosition;
        private System.Windows.Forms.DateTimePicker dtpTransferDate;
        private System.Windows.Forms.NumericUpDown numRate;
        private System.Windows.Forms.TextBox txtOrderNumber;
        private System.Windows.Forms.DateTimePicker dtpOrderDate;
        private System.Windows.Forms.TextBox txtBasis;
        private System.Windows.Forms.TextBox txtComment;
        private System.Windows.Forms.Button btnTransfer;
        private System.Windows.Forms.Button btnCancel;
    }
}