using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Xrm.Sdk;
using McTools.Xrm.Connection;
using XrmToolBox.Extensibility;
using BusinessUnitHierarchySecurityStudio.Helpers;
using BusinessUnitHierarchySecurityStudio.Models;
using BusinessUnitHierarchySecurityStudio.Services;

namespace BusinessUnitHierarchySecurityStudio.UI
{
    public partial class BusinessUnitHierarchyControl : PluginControlBase
    {
        private BusinessUnitDataService? _dataService;

        private List<BusinessUnitItem> _allBUs = new List<BusinessUnitItem>();
        private List<UserItem> _allUsers = new List<UserItem>();
        private List<TeamItem> _allTeams = new List<TeamItem>();

        private BusinessUnitItem? _selectedBU = null;
        private List<UserItem> _currentBUUsers = new List<UserItem>();
        private List<TeamItem> _currentBUTeams = new List<TeamItem>();

        private bool _isBinding = false;
        private bool _isLoadingHierarchy = false;

        public BusinessUnitHierarchyControl()
        {
            InitializeComponent();
        }

        public override void UpdateConnection(IOrganizationService newService, ConnectionDetail detail, string actionName = "", object? parameter = null)
        {
            base.UpdateConnection(newService, detail, actionName, parameter);
            if (newService != null)
            {
                _dataService = new BusinessUnitDataService(newService);
                lblStatus.Text = $"Connected to {detail?.ConnectionName ?? "Dataverse"}.";
                if (!_isLoadingHierarchy && _allBUs.Count == 0)
                {
                    LoadHierarchyData();
                }
            }
        }

        private void BusinessUnitHierarchyControl_Load(object sender, EventArgs e)
        {
            SetupGrids();
            SetupFilters();

            if (Service != null && _allBUs.Count == 0 && !_isLoadingHierarchy)
            {
                _dataService = new BusinessUnitDataService(Service);
                LoadHierarchyData();
            }
            else if (Service == null)
            {
                lblStatus.Text = "Please connect to Dataverse to explore Business Unit hierarchy.";
            }
        }

        private void SetupGrids()
        {
            // Users Grid
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.Columns.Clear();
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FullName", HeaderText = "Full Name", Width = 180 });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Email", HeaderText = "E-Mail Address", Width = 200 });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DomainName", HeaderText = "Domain / UPN", Width = 180 });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ClassificationDisplay", HeaderText = "User Classification", Width = 160 });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "StatusDisplay", HeaderText = "Status", Width = 80 });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DirectRoleCount", HeaderText = "Direct Roles", Width = 90 });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "InheritedRoleCount", HeaderText = "Team Roles", Width = 90 });

            // Teams Grid
            dgvTeams.AutoGenerateColumns = false;
            dgvTeams.Columns.Clear();
            dgvTeams.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "Team Name", Width = 200 });
            dgvTeams.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TeamTypeName", HeaderText = "Team Type", Width = 180 });
            dgvTeams.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AdministratorName", HeaderText = "Administrator", Width = 150 });
            dgvTeams.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AzureActiveDirectoryObjectId", HeaderText = "Entra ID / AAD Object ID", Width = 200 });
            dgvTeams.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "RoleCount", HeaderText = "Assigned Roles", Width = 100 });
            dgvTeams.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Description", HeaderText = "Description", Width = 220 });

            // Roles Grid
            dgvBURoles.AutoGenerateColumns = false;
            dgvBURoles.Columns.Clear();
            dgvBURoles.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "Role Name", Width = 300 });
            dgvBURoles.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "Role ID", Width = 260 });

            // Data Footprint Grid
            dgvFootprint.AutoGenerateColumns = false;
            dgvFootprint.Columns.Clear();
            dgvFootprint.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "EntityDisplayName", HeaderText = "Table Display Name", Width = 240 });
            dgvFootprint.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "EntityLogicalName", HeaderText = "Table Schema Name", Width = 200 });
            dgvFootprint.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UserOwnedCount", HeaderText = "Records Owned by BU", Width = 160 });
        }

        private void SetupFilters()
        {
            cboUserFilter.Items.Clear();
            cboUserFilter.Items.Add("All Users (100%)");
            cboUserFilter.Items.Add("Interactive Licensed Users Only");
            cboUserFilter.Items.Add("Application / S2S Users (#) Only");
            cboUserFilter.Items.Add("Active Users Only");
            cboUserFilter.Items.Add("Disabled Users Only");
            cboUserFilter.SelectedIndex = 0;

            cboTeamFilter.Items.Clear();
            cboTeamFilter.Items.Add("All Team Types (100%)");
            cboTeamFilter.Items.Add("Owner Teams (0)");
            cboTeamFilter.Items.Add("Access Teams (1)");
            cboTeamFilter.Items.Add("Entra ID / AAD Security Groups (2)");
            cboTeamFilter.Items.Add("Entra ID / AAD Office Groups (3)");
            cboTeamFilter.SelectedIndex = 0;
        }

        private void LoadHierarchyData()
        {
            if (_dataService == null || _isLoadingHierarchy) return;

            _isLoadingHierarchy = true;
            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Marquee;
            lblStatus.Text = "Retrieving Business Units, Users, and Teams from Dataverse...";

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Loading Business Unit hierarchy...",
                Work = (worker, args) =>
                {
                    var bus = _dataService.RetrieveBusinessUnits();
                    var users = _dataService.RetrieveUsers();
                    var teams = _dataService.RetrieveTeams();

                    // Pre-compute user and team counts per BU
                    var userGroup = users.GroupBy(u => u.BusinessUnitId).ToDictionary(g => g.Key, g => g.Count());
                    var teamGroup = teams.GroupBy(t => t.BusinessUnitId).ToDictionary(g => g.Key, g => g.Count());

                    foreach (var bu in bus)
                    {
                        if (userGroup.TryGetValue(bu.Id, out int uc)) bu.UserCount = uc;
                        if (teamGroup.TryGetValue(bu.Id, out int tc)) bu.TeamCount = tc;
                    }

                    args.Result = Tuple.Create(bus, users, teams);
                },
                PostWorkCallBack = (args) =>
                {
                    _isLoadingHierarchy = false;
                    progressBar.Visible = false;
                    if (args.Error != null)
                    {
                        MessageBox.Show($"Failed to retrieve Business Unit hierarchy: {args.Error.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        lblStatus.Text = "Hierarchy load failed.";
                        return;
                    }

                    var tuple = (Tuple<List<BusinessUnitItem>, List<UserItem>, List<TeamItem>>)args.Result;
                    _allBUs = tuple.Item1;
                    _allUsers = tuple.Item2;
                    _allTeams = tuple.Item3;

                    // Update Top Cards
                    int activeBUs = _allBUs.Count(b => !b.IsDisabled);
                    int disabledBUs = _allBUs.Count(b => b.IsDisabled);
                    int interactiveUsers = _allUsers.Count(u => u.Classification == UserClassification.Interactive && !u.IsDisabled);
                    int aadTeams = _allTeams.Count(t => t.TeamType == 2 || t.TeamType == 3);

                    lblCardTotalBUsVal.Text = $"{_allBUs.Count} BUs ({activeBUs} Active)";
                    lblCardUsersVal.Text = $"{_allUsers.Count} Users ({interactiveUsers} Interactive)";
                    lblCardTeamsVal.Text = $"{_allTeams.Count} Teams ({aadTeams} Entra ID)";

                    BuildHierarchyTree();
                    lblStatus.Text = $"Hierarchy loaded: {_allBUs.Count} Business Units, {_allUsers.Count} Users, {_allTeams.Count} Teams.";
                }
            });
        }

        private void BuildHierarchyTree()
        {
            tvBusinessUnits.BeginUpdate();
            tvBusinessUnits.Nodes.Clear();

            bool includeDisabled = chkIncludeDisabledBUs.Checked;
            string filterText = txtSearch.Text.Trim();

            var rootBUs = _allBUs.Where(b => b.IsRoot).ToList();

            foreach (var root in rootBUs)
            {
                if (!includeDisabled && root.IsDisabled) continue;

                var rootNode = CreateTreeNode(root);
                tvBusinessUnits.Nodes.Add(rootNode);
                AddChildNodes(rootNode, root, includeDisabled);
            }

            tvBusinessUnits.ExpandAll();
            tvBusinessUnits.EndUpdate();

            if (tvBusinessUnits.Nodes.Count > 0)
            {
                tvBusinessUnits.SelectedNode = tvBusinessUnits.Nodes[0];
            }
        }

        private TreeNode CreateTreeNode(BusinessUnitItem bu)
        {
            string label = $"{bu.Name} ({bu.UserCount} users, {bu.TeamCount} teams)";
            if (bu.IsRoot) label += " ★ [Root]";
            if (bu.IsDisabled) label += " ⛔ [Disabled]";

            var node = new TreeNode(label)
            {
                Tag = bu
            };

            if (bu.IsRoot)
            {
                node.NodeFont = new Font(tvBusinessUnits.Font, FontStyle.Bold);
            }
            if (bu.IsDisabled)
            {
                node.ForeColor = Color.FromArgb(156, 163, 175);
            }

            return node;
        }

        private void AddChildNodes(TreeNode parentNode, BusinessUnitItem parentBU, bool includeDisabled)
        {
            foreach (var child in parentBU.Children)
            {
                if (!includeDisabled && child.IsDisabled) continue;

                var childNode = CreateTreeNode(child);
                parentNode.Nodes.Add(childNode);
                AddChildNodes(childNode, child, includeDisabled);
            }
        }

        private void tvBusinessUnits_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node?.Tag is BusinessUnitItem bu)
            {
                _selectedBU = bu;
                lblCardSelectedBUVal.Text = bu.Name + (bu.IsRoot ? " [Root BU]" : "");

                // Update BU Details Card
                var sb = new StringBuilder();
                sb.AppendLine($"Parent BU: {(bu.IsRoot ? "None (Organization Root)" : bu.ParentBusinessUnitName)}");
                sb.AppendLine($"Division: {(string.IsNullOrEmpty(bu.DivisionName) ? "None specified" : bu.DivisionName)} | Cost Center: {(string.IsNullOrEmpty(bu.CostCenter) ? "N/A" : bu.CostCenter)}");
                sb.AppendLine($"Hierarchy Depth: Level {bu.Depth} | Status: {(bu.IsDisabled ? "Disabled" : "Active")}");
                lblBUDetailsInfo.Text = sb.ToString();

                // Refresh Users & Teams tabs for this BU
                ApplyUserAndTeamFilters();

                // Refresh BU Roles Tab
                LoadBURoles(bu.Id);

                // Update Governance Tab
                lblCurrentParentDesc.Text = bu.IsRoot
                    ? "★ Organization Root Business Unit: Root BUs cannot be re-parented."
                    : $"Current Parent Business Unit: {bu.ParentBusinessUnitName}";

                PopulateEligibleParentBUs(bu);
            }
        }

        private void ApplyUserAndTeamFilters()
        {
            if (_selectedBU == null) return;

            string search = txtSearch.Text.Trim();
            int userFilterIdx = cboUserFilter.SelectedIndex;
            int teamFilterIdx = cboTeamFilter.SelectedIndex;

            try
            {
                _isBinding = true;

                // 1. Users Filter
                var userQuery = _allUsers.Where(u => u.BusinessUnitId == _selectedBU.Id);

                if (userFilterIdx == 1) // Interactive Licensed
                {
                    userQuery = userQuery.Where(u => u.Classification == UserClassification.Interactive && !u.IsDisabled);
                }
                else if (userFilterIdx == 2) // Application / S2S
                {
                    userQuery = userQuery.Where(u => u.Classification == UserClassification.ApplicationUser);
                }
                else if (userFilterIdx == 3) // Active Users Only
                {
                    userQuery = userQuery.Where(u => !u.IsDisabled);
                }
                else if (userFilterIdx == 4) // Disabled Users Only
                {
                    userQuery = userQuery.Where(u => u.IsDisabled);
                }

                if (!string.IsNullOrEmpty(search))
                {
                    userQuery = userQuery.Where(u => u.FullName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                                     u.Email.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                                     u.DomainName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
                }

                _currentBUUsers = userQuery.ToList();
                dgvUsers.DataSource = null;
                dgvUsers.DataSource = _currentBUUsers;
                lblUsersListTitle.Text = $"Users in {_selectedBU.Name} ({_currentBUUsers.Count})";

                // 2. Teams Filter
                var teamQuery = _allTeams.Where(t => t.BusinessUnitId == _selectedBU.Id);

                if (teamFilterIdx == 1) teamQuery = teamQuery.Where(t => t.TeamType == 0); // Owner
                else if (teamFilterIdx == 2) teamQuery = teamQuery.Where(t => t.TeamType == 1); // Access
                else if (teamFilterIdx == 3) teamQuery = teamQuery.Where(t => t.TeamType == 2); // AAD Security
                else if (teamFilterIdx == 4) teamQuery = teamQuery.Where(t => t.TeamType == 3); // AAD Office

                if (!string.IsNullOrEmpty(search))
                {
                    teamQuery = teamQuery.Where(t => t.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                                     t.AdministratorName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
                }

                _currentBUTeams = teamQuery.ToList();
                dgvTeams.DataSource = null;
                dgvTeams.DataSource = _currentBUTeams;
                lblTeamsListTitle.Text = $"Teams in {_selectedBU.Name} ({_currentBUTeams.Count})";

                lstUserRoles.Items.Clear();
                lstTeamRoles.Items.Clear();
            }
            finally
            {
                _isBinding = false;
            }

            // Inspect selected items without modal lockup
            InspectCurrentSelectedUserRoles();
            InspectCurrentSelectedTeamRoles();
        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (_isBinding) return;
            InspectCurrentSelectedUserRoles();
        }

        private void InspectCurrentSelectedUserRoles()
        {
            if (_dataService == null) return;
            if (dgvUsers.CurrentRow?.DataBoundItem is not UserItem user)
            {
                lstUserRoles.Items.Clear();
                lstUserRoles.Items.Add("(No user selected)");
                return;
            }

            lstUserRoles.Items.Clear();
            lstUserRoles.Items.Add($"Loading roles for {user.FullName}...");

            Guid targetUserId = user.Id;

            System.Threading.Tasks.Task.Run(() =>
            {
                return _dataService.RetrieveUserRoles(targetUserId);
            }).ContinueWith(t =>
            {
                if (this.IsDisposed) return;
                try
                {
                    this.BeginInvoke(new Action(() =>
                    {
                        if (this.IsDisposed) return;
                        if (dgvUsers.CurrentRow?.DataBoundItem is UserItem currentUser && currentUser.Id == targetUserId)
                        {
                            lstUserRoles.Items.Clear();
                            if (t.IsFaulted)
                            {
                                lstUserRoles.Items.Add($"Error: {t.Exception?.InnerException?.Message ?? t.Exception?.Message}");
                                return;
                            }

                            var tuple = t.Result;
                            currentUser.DirectRoles = tuple.Item1;
                            currentUser.InheritedTeamRoles = tuple.Item2;

                            if (currentUser.DirectRoles.Count == 0 && currentUser.InheritedTeamRoles.Count == 0)
                            {
                                lstUserRoles.Items.Add("(No security roles assigned)");
                                return;
                            }

                            if (currentUser.DirectRoles.Count > 0)
                            {
                                lstUserRoles.Items.Add($"-- Direct Security Roles ({currentUser.DirectRoles.Count}) --");
                                foreach (var r in currentUser.DirectRoles)
                                {
                                    lstUserRoles.Items.Add($"  ✓ {r.Name}");
                                }
                            }

                            if (currentUser.InheritedTeamRoles.Count > 0)
                            {
                                lstUserRoles.Items.Add($"-- Inherited from Teams ({currentUser.InheritedTeamRoles.Count}) --");
                                foreach (var r in currentUser.InheritedTeamRoles)
                                {
                                    string teamSuffix = !string.IsNullOrEmpty(r.InheritedFromTeam) ? $" (Team: {r.InheritedFromTeam})" : "";
                                    lstUserRoles.Items.Add($"  🛡 {r.Name}{teamSuffix}");
                                }
                            }
                        }
                    }));
                }
                catch { }
            });
        }

        private void dgvTeams_SelectionChanged(object sender, EventArgs e)
        {
            if (_isBinding) return;
            InspectCurrentSelectedTeamRoles();
        }

        private void InspectCurrentSelectedTeamRoles()
        {
            if (_dataService == null) return;
            if (dgvTeams.CurrentRow?.DataBoundItem is not TeamItem team)
            {
                lstTeamRoles.Items.Clear();
                lstTeamRoles.Items.Add("(No team selected)");
                return;
            }

            lstTeamRoles.Items.Clear();
            lstTeamRoles.Items.Add($"Loading roles for team {team.Name}...");

            Guid targetTeamId = team.Id;

            System.Threading.Tasks.Task.Run(() =>
            {
                return _dataService.RetrieveTeamRoles(targetTeamId);
            }).ContinueWith(t =>
            {
                if (this.IsDisposed) return;
                try
                {
                    this.BeginInvoke(new Action(() =>
                    {
                        if (this.IsDisposed) return;
                        if (dgvTeams.CurrentRow?.DataBoundItem is TeamItem currentTeam && currentTeam.Id == targetTeamId)
                        {
                            lstTeamRoles.Items.Clear();
                            if (t.IsFaulted)
                            {
                                lstTeamRoles.Items.Add($"Error: {t.Exception?.InnerException?.Message ?? t.Exception?.Message}");
                                return;
                            }

                            var roles = t.Result;
                            currentTeam.SecurityRoles = roles;

                            if (roles.Count == 0)
                            {
                                lstTeamRoles.Items.Add("(No security roles assigned to this team)");
                                return;
                            }

                            lstTeamRoles.Items.Add($"-- Team Roles ({roles.Count}) --");
                            foreach (var r in roles)
                            {
                                lstTeamRoles.Items.Add($"  🛡 {r.Name}");
                            }
                        }
                    }));
                }
                catch { }
            });
        }

        private void LoadBURoles(Guid buId)
        {
            if (_dataService == null) return;

            dgvBURoles.DataSource = null;
            lblBURolesTitle.Text = $"Loading Security Roles for {_selectedBU?.Name ?? "BU"}...";

            System.Threading.Tasks.Task.Run(() =>
            {
                return _dataService.RetrieveBusinessUnitRoles(buId);
            }).ContinueWith(t =>
            {
                if (this.IsDisposed) return;
                try
                {
                    this.BeginInvoke(new Action(() =>
                    {
                        if (this.IsDisposed) return;
                        if (_selectedBU != null && _selectedBU.Id == buId)
                        {
                            if (!t.IsFaulted && t.Result != null)
                            {
                                var roles = t.Result;
                                dgvBURoles.DataSource = null;
                                dgvBURoles.DataSource = roles;
                                lblBURolesTitle.Text = $"Security Roles anchored to {_selectedBU.Name} ({roles.Count})";
                            }
                            else
                            {
                                lblBURolesTitle.Text = $"Failed to load roles for {_selectedBU.Name}";
                            }
                        }
                    }));
                }
                catch { }
            });
        }

        private void PopulateEligibleParentBUs(BusinessUnitItem currentBU)
        {
            cboTargetParentBU.Items.Clear();

            if (currentBU.IsRoot)
            {
                cboTargetParentBU.Enabled = false;
                btnExecuteReParent.Enabled = false;
                return;
            }

            cboTargetParentBU.Enabled = true;
            btnExecuteReParent.Enabled = true;

            // Find all descendants of currentBU to avoid circular loop
            var descendants = new HashSet<Guid>();
            void CollectDescendants(BusinessUnitItem item)
            {
                descendants.Add(item.Id);
                foreach (var child in item.Children)
                {
                    CollectDescendants(child);
                }
            }
            CollectDescendants(currentBU);

            var eligible = _allBUs.Where(b => !descendants.Contains(b.Id) && !b.IsDisabled).OrderBy(b => b.Name).ToList();

            foreach (var bu in eligible)
            {
                cboTargetParentBU.Items.Add(bu);
            }

            if (cboTargetParentBU.Items.Count > 0)
            {
                // Select current parent if available
                int selectedIdx = 0;
                for (int i = 0; i < cboTargetParentBU.Items.Count; i++)
                {
                    if (cboTargetParentBU.Items[i] is BusinessUnitItem b && currentBU.ParentBusinessUnitId.HasValue && b.Id == currentBU.ParentBusinessUnitId.Value)
                    {
                        selectedIdx = i;
                        break;
                    }
                }
                cboTargetParentBU.SelectedIndex = selectedIdx;
            }
        }

        private void btnMoveUserAction_Click(object sender, EventArgs e)
        {
            MoveUserPrompt();
        }

        private void tsbMoveUser_Click(object sender, EventArgs e)
        {
            MoveUserPrompt();
        }

        private void MoveUserPrompt()
        {
            if (_dataService == null) return;

            var preselectedUser = dgvUsers.CurrentRow?.DataBoundItem as UserItem;
            using var dlg = new MoveUserDialog(_allUsers, _allBUs, preselectedUser, _selectedBU);

            if (dlg.ShowDialog() == DialogResult.OK && dlg.SelectedUser != null && dlg.SelectedTargetBU != null)
            {
                var user = dlg.SelectedUser;
                var targetBU = dlg.SelectedTargetBU;

                progressBar.Visible = true;
                progressBar.Style = ProgressBarStyle.Marquee;
                lblStatus.Text = $"Moving user '{user.FullName}' to '{targetBU.Name}'...";

                WorkAsync(new WorkAsyncInfo
                {
                    Message = $"Moving user {user.FullName}...",
                    Work = (worker, args) =>
                    {
                        _dataService.MoveUserToBusinessUnit(user.Id, targetBU.Id);
                    },
                    PostWorkCallBack = (args) =>
                    {
                        progressBar.Visible = false;
                        if (args.Error != null)
                        {
                            MessageBox.Show($"Failed to move user: {args.Error.Message}", "Move Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            lblStatus.Text = "Move user failed.";
                            return;
                        }

                        MessageBox.Show($"User '{user.FullName}' has been successfully moved to Business Unit '{targetBU.Name}'.\r\n\r\nRemember to verify or reassign security roles in the new Business Unit.", "User Moved Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadHierarchyData();
                    }
                });
            }
        }

        private void btnExecuteReParent_Click(object sender, EventArgs e)
        {
            if (_selectedBU == null || _selectedBU.IsRoot || _dataService == null) return;

            if (cboTargetParentBU.SelectedItem is BusinessUnitItem newParent)
            {
                if (newParent.Id == _selectedBU.ParentBusinessUnitId)
                {
                    MessageBox.Show($"'{newParent.Name}' is already the parent of '{_selectedBU.Name}'.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var confirm = MessageBox.Show(
                    $"Are you sure you want to change the parent of Business Unit '{_selectedBU.Name}' to '{newParent.Name}'?\r\n\r\nThis alters organizational hierarchy, security role inheritance, and record access cascading.",
                    "Confirm BU Re-Parenting",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes) return;

                progressBar.Visible = true;
                progressBar.Style = ProgressBarStyle.Marquee;
                lblStatus.Text = $"Re-parenting '{_selectedBU.Name}' to '{newParent.Name}'...";

                WorkAsync(new WorkAsyncInfo
                {
                    Message = "Re-parenting Business Unit...",
                    Work = (worker, args) =>
                    {
                        _dataService.ReParentBusinessUnit(_selectedBU.Id, newParent.Id);
                    },
                    PostWorkCallBack = (args) =>
                    {
                        progressBar.Visible = false;
                        if (args.Error != null)
                        {
                            MessageBox.Show($"Failed to re-parent Business Unit: {args.Error.Message}", "Re-Parent Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            lblStatus.Text = "Re-parent failed.";
                            return;
                        }

                        MessageBox.Show($"Business Unit '{_selectedBU.Name}' successfully re-parented to '{newParent.Name}'.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadHierarchyData();
                    }
                });
            }
        }

        private void tsbReParentBU_Click(object sender, EventArgs e)
        {
            tabControlDetails.SelectedTab = tabGovernance;
        }

        private void btnRunFootprintAudit_Click(object sender, EventArgs e)
        {
            AuditSelectedBUFootprint();
        }

        private void tsbAuditFootprint_Click(object sender, EventArgs e)
        {
            tabControlDetails.SelectedTab = tabFootprint;
            AuditSelectedBUFootprint();
        }

        private void AuditSelectedBUFootprint()
        {
            if (_selectedBU == null || _dataService == null) return;

            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Marquee;
            lblStatus.Text = $"Auditing record ownership for '{_selectedBU.Name}'...";

            WorkAsync(new WorkAsyncInfo
            {
                Message = $"Auditing record ownership for {_selectedBU.Name}...",
                Work = (worker, args) =>
                {
                    args.Result = _dataService.AuditDataFootprint(_selectedBU.Id);
                },
                PostWorkCallBack = (args) =>
                {
                    progressBar.Visible = false;
                    if (args.Error != null)
                    {
                        MessageBox.Show($"Footprint audit failed: {args.Error.Message}", "Audit Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var results = (List<DataFootprintItem>)args.Result;
                    dgvFootprint.DataSource = null;
                    dgvFootprint.DataSource = results;
                    int total = results.Sum(r => r.TotalRecords);
                    lblFootprintTitle.Text = $"Record Ownership for '{_selectedBU.Name}': {total:N0} total records found across audited tables.";
                    lblStatus.Text = $"Audit complete: {total:N0} records owned by {_selectedBU.Name}.";
                }
            });
        }

        private void tsbExportExcel_Click(object sender, EventArgs e)
        {
            if (_allBUs.Count == 0)
            {
                MessageBox.Show("No Business Unit data loaded to export.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV Spreadsheet (*.csv)|*.csv|All Files (*.*)|*.*",
                FileName = $"Dataverse_BU_Hierarchy_Export_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("SECTION,Business Unit Name,Parent Business Unit,Hierarchy Level,Division,Website,Users Count,Teams Count,Is Disabled,Full Name,Domain / UPN,Email,User Classification,Team Name,Team Type,Administrator");

                    // 1. BUs
                    foreach (var bu in _allBUs.OrderBy(b => b.Depth).ThenBy(b => b.Name))
                    {
                        sb.AppendLine($"BUSINESS_UNIT,\"{EscapeCsv(bu.Name)}\",\"{EscapeCsv(bu.ParentBusinessUnitName)}\",{bu.Depth},\"{EscapeCsv(bu.DivisionName)}\",\"{EscapeCsv(bu.WebsiteUrl)}\",{bu.UserCount},{bu.TeamCount},{bu.IsDisabled},,,,,,,");
                    }

                    // 2. Users
                    foreach (var u in _allUsers.OrderBy(x => x.BusinessUnitName).ThenBy(x => x.FullName))
                    {
                        sb.AppendLine($"USER,\"{EscapeCsv(u.BusinessUnitName)}\",,,,,,,,\"{EscapeCsv(u.FullName)}\",\"{EscapeCsv(u.DomainName)}\",\"{EscapeCsv(u.Email)}\",\"{EscapeCsv(u.ClassificationDisplay)}\",,,");
                    }

                    // 3. Teams
                    foreach (var t in _allTeams.OrderBy(x => x.BusinessUnitName).ThenBy(x => x.Name))
                    {
                        sb.AppendLine($"TEAM,\"{EscapeCsv(t.BusinessUnitName)}\",,,,,,,,,,,,,\"{EscapeCsv(t.Name)}\",\"{EscapeCsv(t.TeamTypeName)}\",\"{EscapeCsv(t.AdministratorName)}\"");
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show($"Business Unit Hierarchy exported successfully to:\r\n{sfd.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to export file: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string EscapeCsv(string? val)
        {
            if (string.IsNullOrEmpty(val)) return string.Empty;
            return val!.Replace("\"", "\"\"");
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyUserAndTeamFilters();
        }

        private void cboUserFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyUserAndTeamFilters();
        }

        private void cboTeamFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyUserAndTeamFilters();
        }

        private void chkIncludeDisabledBUs_CheckedChanged(object sender, EventArgs e)
        {
            BuildHierarchyTree();
        }

        private void btnExpandAll_Click(object sender, EventArgs e)
        {
            tvBusinessUnits.ExpandAll();
        }

        private void btnCollapseAll_Click(object sender, EventArgs e)
        {
            tvBusinessUnits.CollapseAll();
        }

        private void tsbLoad_Click(object sender, EventArgs e)
        {
            LoadHierarchyData();
        }

        private void tsbClose_Click(object sender, EventArgs e)
        {
            CloseTool();
        }

        private void tsbLinkedIn_Click(object sender, EventArgs e)
        {
            SponsorHelper.OpenLinkedInPage();
        }

        private void tsbSponsor_Click(object sender, EventArgs e)
        {
            SponsorHelper.OpenSponsorPage();
        }
    }
}
