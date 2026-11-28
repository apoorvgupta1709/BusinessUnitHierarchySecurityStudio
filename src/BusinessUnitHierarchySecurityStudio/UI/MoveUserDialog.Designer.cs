namespace BusinessUnitHierarchySecurityStudio.UI
{
    partial class MoveUserDialog
    {
        private System.ComponentModel.IContainer components = null;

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
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.cboUser = new System.Windows.Forms.ComboBox();
            this.lblTargetBU = new System.Windows.Forms.Label();
            this.cboTargetBU = new System.Windows.Forms.ComboBox();
            this.lblWarning = new System.Windows.Forms.Label();
            this.btnMove = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblHeader.Location = new System.Drawing.Point(18, 18);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(287, 28);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Move User to Business Unit";
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblUser.Location = new System.Drawing.Point(20, 60);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(107, 20);
            this.lblUser.TabIndex = 1;
            this.lblUser.Text = "Selected User:";
            // 
            // cboUser
            // 
            this.cboUser.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cboUser.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUser.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboUser.FormattingEnabled = true;
            this.cboUser.Location = new System.Drawing.Point(22, 85);
            this.cboUser.Name = "cboUser";
            this.cboUser.Size = new System.Drawing.Size(460, 29);
            this.cboUser.TabIndex = 2;
            // 
            // lblTargetBU
            // 
            this.lblTargetBU.AutoSize = true;
            this.lblTargetBU.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTargetBU.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTargetBU.Location = new System.Drawing.Point(20, 130);
            this.lblTargetBU.Name = "lblTargetBU";
            this.lblTargetBU.Size = new System.Drawing.Size(162, 20);
            this.lblTargetBU.TabIndex = 3;
            this.lblTargetBU.Text = "Target Business Unit:";
            // 
            // cboTargetBU
            // 
            this.cboTargetBU.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cboTargetBU.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboTargetBU.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTargetBU.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboTargetBU.FormattingEnabled = true;
            this.cboTargetBU.Location = new System.Drawing.Point(22, 155);
            this.cboTargetBU.Name = "cboTargetBU";
            this.cboTargetBU.Size = new System.Drawing.Size(460, 29);
            this.cboTargetBU.TabIndex = 4;
            // 
            // lblWarning
            // 
            this.lblWarning.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(243)))), ((int)(((byte)(199)))));
            this.lblWarning.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblWarning.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblWarning.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(64)))), ((int)(((byte)(14)))));
            this.lblWarning.Location = new System.Drawing.Point(22, 200);
            this.lblWarning.Name = "lblWarning";
            this.lblWarning.Padding = new System.Windows.Forms.Padding(8);
            this.lblWarning.Size = new System.Drawing.Size(460, 65);
            this.lblWarning.TabIndex = 5;
            this.lblWarning.Text = "ℹ Notice: In Microsoft Dataverse, moving a user to a different Business Unit disassociates their existing Security Roles. Be sure to check or reassign roles in the target BU.";
            // 
            // btnMove
            // 
            this.btnMove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnMove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMove.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnMove.ForeColor = System.Drawing.Color.White;
            this.btnMove.Location = new System.Drawing.Point(265, 280);
            this.btnMove.Name = "btnMove";
            this.btnMove.Size = new System.Drawing.Size(120, 34);
            this.btnMove.TabIndex = 6;
            this.btnMove.Text = "👤 Move User";
            this.btnMove.UseVisualStyleBackColor = false;
            this.btnMove.Click += new System.EventHandler(this.btnMove_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnCancel.Location = new System.Drawing.Point(395, 280);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(87, 34);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // MoveUserDialog
            // 
            this.AcceptButton = this.btnMove;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(504, 330);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnMove);
            this.Controls.Add(this.lblWarning);
            this.Controls.Add(this.cboTargetBU);
            this.Controls.Add(this.lblTargetBU);
            this.Controls.Add(this.cboUser);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.lblHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MoveUserDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Move User Business Unit";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.ComboBox cboUser;
        private System.Windows.Forms.Label lblTargetBU;
        private System.Windows.Forms.ComboBox cboTargetBU;
        private System.Windows.Forms.Label lblWarning;
        private System.Windows.Forms.Button btnMove;
        private System.Windows.Forms.Button btnCancel;
    }
}
