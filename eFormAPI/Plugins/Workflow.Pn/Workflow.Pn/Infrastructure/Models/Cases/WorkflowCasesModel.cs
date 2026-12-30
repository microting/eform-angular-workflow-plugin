// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Workflow.Pn.Infrastructure.Models.Cases
{
    using System;

    public class WorkflowCasesModel
    {
        public int Id { get; set; }

        public DateTime UpdatedAt { get; set; }

        public DateTime DateOfIncident { get; set; }

        public string CreatedBySiteName { get; set; }

        public string IncidentType { get; set; }

        public string IncidentPlace { get; set; }

        public bool PhotosExist { get; set; }

        public int? NumberOfPhotos { get; set; }

        public string Description { get; set; }

        public DateTime? Deadline { get; set; }

        public string ActionPlan { get; set; }

        public string SolvedBy { get; set; }

        public int? ToBeSolvedById { get; set; }

        public string StatusName { get; set; }

        public int? Status { get; set; }
    }
}
