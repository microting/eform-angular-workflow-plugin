// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Workflow.Pn.Infrastructure.Data.Seed.Data
{
    using Microting.eFormApi.BasePn.Infrastructure.Database.Entities;

    //using Microting.eFormApi.BasePn.Infrastructure.Database.Entities;

    public static class WorkflowPermissionsSeedData
    {
        public static PluginPermission[] Data => new[]
        {
            new PluginPermission
            {
                PermissionName = "Access Workflow Plugin",
                ClaimName = "workflow_plugin_access",
            },
        };
    }
}