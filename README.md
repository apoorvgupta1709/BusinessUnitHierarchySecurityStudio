# BusinessUnit Hierarchy & Security Studio for XrmToolBox

[![XrmToolBox Plugin](https://img.shields.io/badge/XrmToolBox-Plugin-blue.svg)](https://www.xrmtoolbox.com)
[![NuGet](https://img.shields.io/nuget/v/BusinessUnitHierarchySecurityStudio.svg)](https://www.nuget.org/packages/BusinessUnitHierarchySecurityStudio)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![GitHub Sponsors](https://img.shields.io/badge/Sponsor-%E2%9D%A4-pink.svg)](https://github.com/sponsors/apoorvgupta1709)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-Connect-0A66C2.svg)](https://www.linkedin.com/in/apoorv-gupta-298825185/)

**BusinessUnit Hierarchy & Security Studio** is a modern, enterprise-grade XrmToolBox plugin designed for Microsoft Dataverse and Dynamics 365 administrators, security architects, and governance leads. It delivers an intuitive, high-performance interface for visualizing Business Unit hierarchy trees, auditing direct and team-inherited user security roles, managing Entra ID (Azure AD) group teams, safely re-parenting business units, and analyzing BU-level record ownership data footprints.

---

## 🌟 The Problem Statement

In Microsoft Dataverse and Dynamics 365, Business Units (BUs) represent the fundamental security boundary for record ownership, role inheritance, and data isolation. However, native Power Platform administrative portals and legacy tools suffer from major drawbacks:
- **Cluttered User Lists**: Traditional tools present a flat list of users mixing bot accounts, service principals, Power Automate S2S flow users, and system accounts with actual human users.
- **Hidden Role Inheritance**: Administrators cannot easily determine whether a user's permissions stem from a directly assigned security role or are inherited from an Owner Team or Entra ID Security Group Team.
- **Risky Re-Parenting**: Moving a Business Unit or changing a user's Business Unit in the native UI has cascading security consequences (Dataverse removes user roles upon BU change) with zero safety checks or guidance.
- **Zero Data Footprint Visibility**: Administrators cannot quickly tell how many records are owned by users or teams in a specific Business Unit before attempting to restructure or disable it.

---

## 🚀 Key Features

### 1. 🌳 Interactive Hierarchical Tree & Depth Explorer
- **Visual Organization Tree**: Renders the complete Business Unit hierarchy from Organization Root down to child divisions.
- **Root & Disabled BU Badges**: Clear visual differentiation for Root BUs (`★ [Root]`) and deactivated units (`⛔ [Disabled]`).
- **Live BU Metrics**: Node labels display live user and team counts per Business Unit.
- **Search & Quick Expansion**: Instant search box and 1-click `Expand All` / `Collapse All` controls.

### 2. 👥 Smart User Classification & Security Role Inspector
- **Intelligent Classification Filter**:
  - `Interactive Licensed Users Only`: Focus on real human business users.
  - `Application / S2S Users Only`: Filter Service Principals, Copilot Studio bots, and automated flow runners (`#`).
  - `Active vs. Disabled Users`: Quickly identify inactive accounts that still consume permissions.
- **Security Role Inspector**:
  - Direct Security Roles (assigned directly to the user).
  - Inherited Security Roles (inherited dynamically via Owner Teams or Entra ID Group Teams).

### 3. 🛡 Enterprise Teams & Entra ID (Azure AD) Sync Audit
- **Categorized Team Types**:
  - `Owner Teams (0)`
  - `Access Teams (1)`
  - `Entra ID / AAD Security Groups (2)`
  - `Entra ID / AAD Office Groups (3)`
- **AAD Object ID Inspection**: View Azure Active Directory Object IDs for cloud-synced security teams.
- **Assigned Team Security Roles**: Select any team to inspect all security privileges granted to its members.

### 4. 🏢 Safe Business Unit Re-Parenting & User Migration
- **Move User to Another Business Unit**: Change user BU membership with clear alerts regarding role disassociation.
- **Safe BU Re-Parenting**: Move child Business Units under new parent nodes with circular loop prevention (preventing a BU from becoming a child of its own descendant).

### 5. 📊 Data Footprint & Record Ownership Audit
- Audit total records owned across core tables (`Accounts`, `Contacts`, `Leads`, `Opportunities`, `Cases`, `Tasks`, `Phone Calls`, `Emails`, `Appointments`) by users and teams in the selected Business Unit using fast aggregate queries.

### 6. 📥 Comprehensive Community-Grade Matrix Export
- Export complete organizational hierarchy, user classifications, and team breakdowns to Excel/CSV in a single click.

---

## 📦 Installation

### Option 1: Via XrmToolBox Tool Library (Recommended)
1. Launch **XrmToolBox**.
2. Open **Configuration** ➔ **Tool Library**.
3. Search for **BusinessUnit Hierarchy & Security Studio**.
4. Click **Install**.

### Option 2: Via NuGet Package
```bash
Install-Package BusinessUnitHierarchySecurityStudio
```

### Option 3: Manual Installation
1. Download `BusinessUnitHierarchySecurityStudio.dll` and `BusinessUnitHierarchySecurityStudio.pdb` from the [Releases](https://github.com/apoorvgupta1709/BusinessUnitHierarchySecurityStudio/releases) page.
2. Copy files to:
   - `%APPDATA%\MscrmTools\XrmToolBox\Plugins\`
   - or `<XrmToolBox_Directory>\Plugins\`
3. Restart XrmToolBox.

---

## 🤝 Contributing & Community

- **Sponsor & Pro Development**: Support maintenance on [GitHub Sponsors](https://github.com/sponsors/apoorvgupta1709).
- **LinkedIn**: Connect with [Apoorv Gupta on LinkedIn](https://www.linkedin.com/in/apoorv-gupta-298825185/).
- **Issues & Suggestions**: Submit bug reports and feature requests on [GitHub Issues](https://github.com/apoorvgupta1709/BusinessUnitHierarchySecurityStudio/issues).

---

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

Developed with ❤️ by **Apoorv Gupta**.
