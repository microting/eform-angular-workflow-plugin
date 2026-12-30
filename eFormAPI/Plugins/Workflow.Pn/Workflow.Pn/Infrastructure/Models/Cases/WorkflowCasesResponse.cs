// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Workflow.Pn.Infrastructure.Models.Cases
{
    using Microting.eFormApi.BasePn.Infrastructure.Models.Common;

    public class WorkflowCasesResponse : PaginationModel
    {
        public string Sort { get; set; }

        public bool IsSortDsc { get; set; }

        public string NameFilter { get; set; }
    }
}