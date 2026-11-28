using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BusinessUnitHierarchySecurityStudio.Models;

namespace BusinessUnitHierarchySecurityStudio.UI
{
    public partial class MoveUserDialog : Form
    {
        public UserItem? SelectedUser => cboUser.SelectedItem as UserItem;
        public BusinessUnitItem? SelectedTargetBU => cboTargetBU.SelectedItem as BusinessUnitItem;

        public MoveUserDialog(List<UserItem> users, List<BusinessUnitItem> businessUnits, UserItem? preselectedUser = null, BusinessUnitItem? currentBU = null)
        {
            InitializeComponent();

            cboUser.Items.Clear();
            foreach (var u in users.OrderBy(x => x.FullName))
            {
                cboUser.Items.Add(u);
            }

            if (preselectedUser != null && cboUser.Items.Contains(preselectedUser))
            {
                cboUser.SelectedItem = preselectedUser;
            }
            else if (cboUser.Items.Count > 0)
            {
                cboUser.SelectedIndex = 0;
            }

            cboTargetBU.Items.Clear();
            foreach (var bu in businessUnits.Where(b => !b.IsDisabled).OrderBy(x => x.Name))
            {
                cboTargetBU.Items.Add(bu);
            }

            if (cboTargetBU.Items.Count > 0)
            {
                // Select a BU other than current if possible
                int idx = 0;
                for (int i = 0; i < cboTargetBU.Items.Count; i++)
                {
                    if (cboTargetBU.Items[i] is BusinessUnitItem b && currentBU != null && b.Id != currentBU.Id)
                    {
                        idx = i;
                        break;
                    }
                }
                cboTargetBU.SelectedIndex = idx;
            }
        }

        private void btnMove_Click(object sender, EventArgs e)
        {
            if (SelectedUser == null)
            {
                MessageBox.Show("Please select a user to move.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (SelectedTargetBU == null)
            {
                MessageBox.Show("Please select a target Business Unit.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (SelectedUser.BusinessUnitId == SelectedTargetBU.Id)
            {
                MessageBox.Show($"User '{SelectedUser.FullName}' already belongs to '{SelectedTargetBU.Name}'.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Are you sure you want to move user '{SelectedUser.FullName}' from their current Business Unit to '{SelectedTargetBU.Name}'?\r\n\r\nNote: Existing security roles will be disassociated per Dataverse platform rules.",
                "Confirm Move User",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
