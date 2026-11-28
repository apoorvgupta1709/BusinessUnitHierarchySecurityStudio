using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Crm.Sdk.Messages;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Query;
using BusinessUnitHierarchySecurityStudio.Models;

namespace BusinessUnitHierarchySecurityStudio.Services
{
    public class BusinessUnitDataService
    {
        private readonly IOrganizationService _service;

        public BusinessUnitDataService(IOrganizationService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        public List<BusinessUnitItem> RetrieveBusinessUnits()
        {
            var qe = new QueryExpression("businessunit")
            {
                ColumnSet = new ColumnSet(
                    "businessunitid",
                    "name",
                    "parentbusinessunitid",
                    "divisionname",
                    "websiteurl",
                    "isdisabled",
                    "createdon",
                    "modifiedon"
                ),
                Criteria = new FilterExpression(LogicalOperator.And)
            };
            qe.AddOrder("name", OrderType.Ascending);

            var resp = _service.RetrieveMultiple(qe);
            var list = new List<BusinessUnitItem>();

            foreach (var ent in resp.Entities)
            {
                var bu = new BusinessUnitItem
                {
                    Id = ent.Id,
                    Name = ent.GetAttributeValue<string>("name") ?? "Unnamed BU",
                    DivisionName = ent.GetAttributeValue<string>("divisionname") ?? string.Empty,
                    WebsiteUrl = ent.GetAttributeValue<string>("websiteurl") ?? string.Empty,
                    IsDisabled = ent.GetAttributeValue<bool>("isdisabled"),
                    CreatedOn = ent.GetAttributeValue<DateTime?>("createdon"),
                    ModifiedOn = ent.GetAttributeValue<DateTime?>("modifiedon")
                };

                if (ent.Contains("parentbusinessunitid") && ent["parentbusinessunitid"] is EntityReference parentRef)
                {
                    bu.ParentBusinessUnitId = parentRef.Id;
                    bu.ParentBusinessUnitName = parentRef.Name ?? string.Empty;
                }

                list.Add(bu);
            }

            // Build hierarchical tree links & calculate depth
            var buMap = list.ToDictionary(b => b.Id);
            foreach (var bu in list)
            {
                if (bu.ParentBusinessUnitId.HasValue && buMap.TryGetValue(bu.ParentBusinessUnitId.Value, out var parentBu))
                {
                    parentBu.Children.Add(bu);
                    bu.ParentBusinessUnitName = parentBu.Name;
                }
            }

            // Assign depths
            void AssignDepth(BusinessUnitItem item, int depth)
            {
                item.Depth = depth;
                foreach (var child in item.Children)
                {
                    AssignDepth(child, depth + 1);
                }
            }

            foreach (var root in list.Where(b => b.IsRoot))
            {
                AssignDepth(root, 0);
            }

            return list;
        }

        public List<UserItem> RetrieveUsers(Guid? businessUnitId = null)
        {
            var qe = new QueryExpression("systemuser")
            {
                ColumnSet = new ColumnSet(
                    "systemuserid",
                    "fullname",
                    "domainname",
                    "internalemailaddress",
                    "title",
                    "isdisabled",
                    "businessunitid",
                    "applicationid",
                    "accessmode"
                ),
                Criteria = new FilterExpression(LogicalOperator.And)
            };

            if (businessUnitId.HasValue && businessUnitId.Value != Guid.Empty)
            {
                qe.Criteria.AddCondition("businessunitid", ConditionOperator.Equal, businessUnitId.Value);
            }

            qe.AddOrder("fullname", OrderType.Ascending);

            var resp = _service.RetrieveMultiple(qe);
            var list = new List<UserItem>();

            foreach (var ent in resp.Entities)
            {
                Guid buId = Guid.Empty;
                string buName = string.Empty;
                if (ent.Contains("businessunitid") && ent["businessunitid"] is EntityReference buRef)
                {
                    buId = buRef.Id;
                    buName = buRef.Name ?? string.Empty;
                }

                string domain = ent.GetAttributeValue<string>("domainname") ?? string.Empty;
                string full = ent.GetAttributeValue<string>("fullname") ?? domain;
                Guid? appId = ent.GetAttributeValue<Guid?>("applicationid");
                bool isAppUser = appId.HasValue && appId.Value != Guid.Empty;

                var classification = UserClassification.Interactive;
                if (isAppUser || full.StartsWith("#") || domain.StartsWith("#") || domain.IndexOf("service", StringComparison.OrdinalIgnoreCase) >= 0 || domain.IndexOf("flow", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    classification = UserClassification.ApplicationUser;
                    isAppUser = true;
                }
                else if (full.Equals("SYSTEM", StringComparison.OrdinalIgnoreCase) || full.Equals("INTEGRATION", StringComparison.OrdinalIgnoreCase))
                {
                    classification = UserClassification.System;
                }

                var user = new UserItem
                {
                    Id = ent.Id,
                    FullName = full,
                    DomainName = domain,
                    Email = ent.GetAttributeValue<string>("internalemailaddress") ?? string.Empty,
                    Title = ent.GetAttributeValue<string>("title") ?? string.Empty,
                    IsDisabled = ent.GetAttributeValue<bool>("isdisabled"),
                    IsApplicationUser = isAppUser,
                    ApplicationId = appId,
                    BusinessUnitId = buId,
                    BusinessUnitName = buName,
                    Classification = classification
                };

                list.Add(user);
            }

            return list;
        }

        public List<TeamItem> RetrieveTeams(Guid? businessUnitId = null)
        {
            var qe = new QueryExpression("team")
            {
                ColumnSet = new ColumnSet(
                    "teamid",
                    "name",
                    "teamtype",
                    "businessunitid",
                    "administratorid",
                    "azureactivedirectoryobjectid",
                    "description",
                    "isdefault"
                ),
                Criteria = new FilterExpression(LogicalOperator.And)
            };

            if (businessUnitId.HasValue && businessUnitId.Value != Guid.Empty)
            {
                qe.Criteria.AddCondition("businessunitid", ConditionOperator.Equal, businessUnitId.Value);
            }

            qe.AddOrder("name", OrderType.Ascending);

            var resp = _service.RetrieveMultiple(qe);
            var list = new List<TeamItem>();

            foreach (var ent in resp.Entities)
            {
                Guid buId = Guid.Empty;
                string buName = string.Empty;
                if (ent.Contains("businessunitid") && ent["businessunitid"] is EntityReference buRef)
                {
                    buId = buRef.Id;
                    buName = buRef.Name ?? string.Empty;
                }

                string adminName = string.Empty;
                if (ent.Contains("administratorid") && ent["administratorid"] is EntityReference adminRef)
                {
                    adminName = adminRef.Name ?? string.Empty;
                }

                int teamTypeVal = 0;
                if (ent.Contains("teamtype") && ent["teamtype"] is OptionSetValue opt)
                {
                    teamTypeVal = opt.Value;
                }

                var team = new TeamItem
                {
                    Id = ent.Id,
                    Name = ent.GetAttributeValue<string>("name") ?? "Unnamed Team",
                    TeamType = teamTypeVal,
                    BusinessUnitId = buId,
                    BusinessUnitName = buName,
                    AdministratorName = adminName,
                    AzureActiveDirectoryObjectId = ent.GetAttributeValue<Guid?>("azureactivedirectoryobjectid"),
                    Description = ent.GetAttributeValue<string>("description") ?? string.Empty
                };

                list.Add(team);
            }

            return list;
        }

        public Tuple<List<SecurityRoleItem>, List<SecurityRoleItem>> RetrieveUserRoles(Guid userId)
        {
            var directRoles = new List<SecurityRoleItem>();
            var inheritedRoles = new List<SecurityRoleItem>();

            // 1. Direct Roles (systemuserroles -> role)
            var qeDirect = new QueryExpression("role")
            {
                ColumnSet = new ColumnSet("roleid", "name", "businessunitid", "parentrootroleid")
            };
            var linkUser = qeDirect.AddLink("systemuserroles", "roleid", "roleid");
            linkUser.LinkCriteria.AddCondition("systemuserid", ConditionOperator.Equal, userId);
            qeDirect.AddOrder("name", OrderType.Ascending);

            var directResp = _service.RetrieveMultiple(qeDirect);
            foreach (var r in directResp.Entities)
            {
                Guid buId = Guid.Empty;
                string buName = string.Empty;
                if (r.Contains("businessunitid") && r["businessunitid"] is EntityReference buRef)
                {
                    buId = buRef.Id;
                    buName = buRef.Name ?? string.Empty;
                }

                directRoles.Add(new SecurityRoleItem
                {
                    Id = r.Id,
                    Name = r.GetAttributeValue<string>("name") ?? "Role",
                    BusinessUnitId = buId,
                    BusinessUnitName = buName,
                    IsInherited = false
                });
            }

            // 2. Inherited Roles from Teams (teammembership -> team -> teamroles -> role)
            var qeInherited = new QueryExpression("role")
            {
                ColumnSet = new ColumnSet("roleid", "name", "businessunitid")
            };
            var linkTeamRoles = qeInherited.AddLink("teamroles", "roleid", "roleid");
            var linkTeam = linkTeamRoles.AddLink("team", "teamid", "teamid");
            linkTeam.Columns = new ColumnSet("name");
            linkTeam.EntityAlias = "t";

            var linkMembership = linkTeam.AddLink("teammembership", "teamid", "teamid");
            linkMembership.LinkCriteria.AddCondition("systemuserid", ConditionOperator.Equal, userId);

            var inhResp = _service.RetrieveMultiple(qeInherited);
            foreach (var r in inhResp.Entities)
            {
                Guid buId = Guid.Empty;
                string buName = string.Empty;
                if (r.Contains("businessunitid") && r["businessunitid"] is EntityReference buRef)
                {
                    buId = buRef.Id;
                    buName = buRef.Name ?? string.Empty;
                }

                string teamName = string.Empty;
                if (r.Contains("t.name"))
                {
                    teamName = r.GetAttributeValue<AliasedValue>("t.name")?.Value?.ToString() ?? string.Empty;
                }

                inheritedRoles.Add(new SecurityRoleItem
                {
                    Id = r.Id,
                    Name = r.GetAttributeValue<string>("name") ?? "Role",
                    BusinessUnitId = buId,
                    BusinessUnitName = buName,
                    IsInherited = true,
                    InheritedFromTeam = teamName
                });
            }

            return Tuple.Create(directRoles, inheritedRoles);
        }

        public List<SecurityRoleItem> RetrieveTeamRoles(Guid teamId)
        {
            var list = new List<SecurityRoleItem>();
            var qe = new QueryExpression("role")
            {
                ColumnSet = new ColumnSet("roleid", "name", "businessunitid")
            };
            var linkTeamRoles = qe.AddLink("teamroles", "roleid", "roleid");
            linkTeamRoles.LinkCriteria.AddCondition("teamid", ConditionOperator.Equal, teamId);
            qe.AddOrder("name", OrderType.Ascending);

            var resp = _service.RetrieveMultiple(qe);
            foreach (var r in resp.Entities)
            {
                Guid buId = Guid.Empty;
                string buName = string.Empty;
                if (r.Contains("businessunitid") && r["businessunitid"] is EntityReference buRef)
                {
                    buId = buRef.Id;
                    buName = buRef.Name ?? string.Empty;
                }

                list.Add(new SecurityRoleItem
                {
                    Id = r.Id,
                    Name = r.GetAttributeValue<string>("name") ?? "Role",
                    BusinessUnitId = buId,
                    BusinessUnitName = buName
                });
            }

            return list;
        }

        public List<SecurityRoleItem> RetrieveBusinessUnitRoles(Guid businessUnitId)
        {
            var list = new List<SecurityRoleItem>();
            var qe = new QueryExpression("role")
            {
                ColumnSet = new ColumnSet("roleid", "name", "businessunitid"),
                Criteria = new FilterExpression(LogicalOperator.And)
            };
            qe.Criteria.AddCondition("businessunitid", ConditionOperator.Equal, businessUnitId);
            qe.AddOrder("name", OrderType.Ascending);

            var resp = _service.RetrieveMultiple(qe);
            foreach (var r in resp.Entities)
            {
                list.Add(new SecurityRoleItem
                {
                    Id = r.Id,
                    Name = r.GetAttributeValue<string>("name") ?? "Role",
                    BusinessUnitId = businessUnitId
                });
            }

            return list;
        }

        public void MoveUserToBusinessUnit(Guid userId, Guid targetBusinessUnitId)
        {
            var req = new SetBusinessSystemUserRequest
            {
                UserId = userId,
                BusinessId = targetBusinessUnitId,
                ReassignPrincipal = new EntityReference("systemuser", userId)
            };
            _service.Execute(req);
        }

        public void ReParentBusinessUnit(Guid businessUnitId, Guid newParentBusinessUnitId)
        {
            var req = new SetParentBusinessUnitRequest
            {
                BusinessUnitId = businessUnitId,
                ParentId = newParentBusinessUnitId
            };
            _service.Execute(req);
        }

        public List<DataFootprintItem> AuditDataFootprint(Guid businessUnitId)
        {
            var list = new List<DataFootprintItem>();

            var entitiesToAudit = new (string Logical, string Display)[]
            {
                ("account", "Accounts"),
                ("contact", "Contacts"),
                ("lead", "Leads"),
                ("opportunity", "Opportunities"),
                ("incident", "Cases / Tickets"),
                ("task", "Tasks"),
                ("phonecall", "Phone Calls"),
                ("email", "Emails"),
                ("appointment", "Appointments")
            };

            foreach (var item in entitiesToAudit)
            {
                try
                {
                    string fetchXml = $@"
                        <fetch aggregate='true'>
                            <entity name='{item.Logical}'>
                                <attribute name='{item.Logical}id' aggregate='count' alias='totalcount'/>
                                <filter>
                                    <condition attribute='owningbusinessunit' operator='eq' value='{businessUnitId}'/>
                                </filter>
                            </entity>
                        </fetch>";

                    var result = _service.RetrieveMultiple(new FetchExpression(fetchXml));
                    int count = 0;
                    if (result.Entities.Count > 0 && result.Entities[0].Contains("totalcount"))
                    {
                        var val = result.Entities[0].GetAttributeValue<AliasedValue>("totalcount")?.Value;
                        if (val is int i) count = i;
                    }

                    list.Add(new DataFootprintItem
                    {
                        EntityLogicalName = item.Logical,
                        EntityDisplayName = item.Display,
                        UserOwnedCount = count
                    });
                }
                catch
                {
                    // If entity is not active/available in this org, skip gracefully
                }
            }

            return list;
        }
    }
}
