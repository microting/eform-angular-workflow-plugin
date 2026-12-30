// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;

namespace Workflow.Pn.Infrastructure.Models.Settings
{
    public class WorkflowSettingsModel
    {
        public int? FolderId { get; set; }
        public int? FolderTasksId { get; set; }
        public List<SiteNameModel> AssignedSites { get; set; } = new List<SiteNameModel>();
    }
}