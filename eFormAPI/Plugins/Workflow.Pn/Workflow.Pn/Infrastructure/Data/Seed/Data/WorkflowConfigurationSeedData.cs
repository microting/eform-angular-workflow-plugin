// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Workflow.Pn.Infrastructure.Data.Seed.Data
{
    using Microting.eFormApi.BasePn.Abstractions;
    using Microting.eFormApi.BasePn.Infrastructure.Database.Entities;
    using Models.Settings;

    public class WorkflowConfigurationSeedData : IPluginConfigurationSeedData
    {
        public PluginConfigurationValue[] Data => new[]
        {
            new PluginConfigurationValue
            {
                Name = $"WorkflowBaseSettings:{nameof(WorkflowBaseSettings.FirstEformId)}",
                Value = 0.ToString(),
            },
            new PluginConfigurationValue
            {
                Name = $"WorkflowBaseSettings:{nameof(WorkflowBaseSettings.SecondEformId)}",
                Value = 0.ToString(),
            },
            new PluginConfigurationValue
            {
                Name = $"WorkflowBaseSettings:{nameof(WorkflowBaseSettings.FolderId)}",
                Value = 0.ToString(),
            },
            new PluginConfigurationValue
            {
                Name = $"WorkflowBaseSettings:{nameof(WorkflowBaseSettings.FolderTasksId)}",
                Value = 0.ToString(),
            },
            new PluginConfigurationValue
            {
                Name = $"WorkflowBaseSettings:{nameof(WorkflowBaseSettings.IncidentPlaceListId)}",
                Value = 0.ToString(),
            },
            new PluginConfigurationValue
            {
                Name = $"WorkflowBaseSettings:{nameof(WorkflowBaseSettings.IncidentTypeListId)}",
                Value = 0.ToString(),
            },
            new PluginConfigurationValue
            {
                Name = $"WorkflowBaseSettings:{nameof(WorkflowBaseSettings.InstructionseFormId)}",
                Value = 0.ToString(),
            },
        };
    }
}
