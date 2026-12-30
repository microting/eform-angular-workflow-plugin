// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Workflow.Pn.Infrastructure.Models.Settings
{
    public class WorkflowBaseSettings
    {
        public int FirstEformId { get; set; }

        public int SecondEformId { get; set; }

        public int FolderId { get; set; }

        public int FolderTasksId { get; set; }

        public int IncidentPlaceListId { get; set; }

        public int IncidentTypeListId { get; set; }

        public int InstructionseFormId { get; set; }
    }
}