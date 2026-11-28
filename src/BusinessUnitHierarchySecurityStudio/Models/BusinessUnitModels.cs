using System;
using System.Collections.Generic;

namespace BusinessUnitHierarchySecurityStudio.Models
{
    public class BusinessUnitItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid? ParentBusinessUnitId { get; set; }
        public string ParentBusinessUnitName { get; set; } = string.Empty;
        public string DivisionName { get; set; } = string.Empty;
        public string WebsiteUrl { get; set; } = string.Empty;
        public string CostCenter { get; set; } = string.Empty;
        public bool IsDisabled { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public int UserCount { get; set; }
        public int TeamCount { get; set; }
        public int Depth { get; set; }
        public bool IsRoot => !ParentBusinessUnitId.HasValue || ParentBusinessUnitId == Guid.Empty;

        public List<BusinessUnitItem> Children { get; } = new List<BusinessUnitItem>();

        public override string ToString() => IsDisabled ? $"{Name} (Disabled)" : Name;
    }

    public enum UserClassification
    {
        All = 0,
        Interactive = 1,
        ApplicationUser = 2,
        System = 3
    }

    public class UserItem
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string DomainName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public bool IsDisabled { get; set; }
        public bool IsApplicationUser { get; set; }
        public Guid? ApplicationId { get; set; }
        public Guid BusinessUnitId { get; set; }
        public string BusinessUnitName { get; set; } = string.Empty;
        public UserClassification Classification { get; set; } = UserClassification.Interactive;

        public string StatusDisplay => IsDisabled ? "Disabled" : "Active";
        public string ClassificationDisplay => Classification switch
        {
            UserClassification.Interactive => "Interactive Licensed User",
            UserClassification.ApplicationUser => "Application / S2S User",
            UserClassification.System => "System / Internal Account",
            _ => "User"
        };

        public List<SecurityRoleItem> DirectRoles { get; set; } = new List<SecurityRoleItem>();
        public List<SecurityRoleItem> InheritedTeamRoles { get; set; } = new List<SecurityRoleItem>();

        public int DirectRoleCount => DirectRoles.Count;
        public int InheritedRoleCount => InheritedTeamRoles.Count;
        public int TotalRoleCount => DirectRoleCount + InheritedRoleCount;
    }

    public class TeamItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int TeamType { get; set; } // 0=Owner, 1=Access, 2=AAD Security Group, 3=AAD Office Group
        public Guid BusinessUnitId { get; set; }
        public string BusinessUnitName { get; set; } = string.Empty;
        public string AdministratorName { get; set; } = string.Empty;
        public Guid? AzureActiveDirectoryObjectId { get; set; }
        public string Description { get; set; } = string.Empty;
        public int MemberCount { get; set; }

        public string TeamTypeName => TeamType switch
        {
            0 => "Owner Team",
            1 => "Access Team",
            2 => "Entra ID (AAD) Security Group",
            3 => "Entra ID (AAD) Office Group",
            _ => $"Custom ({TeamType})"
        };

        public List<SecurityRoleItem> SecurityRoles { get; set; } = new List<SecurityRoleItem>();
        public int RoleCount => SecurityRoles.Count;
    }

    public class SecurityRoleItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid BusinessUnitId { get; set; }
        public string BusinessUnitName { get; set; } = string.Empty;
        public Guid? ParentRoleId { get; set; }
        public bool IsInherited { get; set; }
        public string InheritedFromTeam { get; set; } = string.Empty;

        public override string ToString() => Name;
    }

    public class DataFootprintItem
    {
        public string EntityLogicalName { get; set; } = string.Empty;
        public string EntityDisplayName { get; set; } = string.Empty;
        public int UserOwnedCount { get; set; }
        public int TeamOwnedCount { get; set; }
        public int TotalRecords => UserOwnedCount + TeamOwnedCount;
    }
}
