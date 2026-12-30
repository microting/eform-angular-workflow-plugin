// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.IO;
using Microsoft.AspNetCore.Mvc;

namespace Workflow.Pn.Services.WorkflowCasesService
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Infrastructure.Models;
    using Microting.eFormApi.BasePn.Infrastructure.Models.API;
    using Microting.eFormApi.BasePn.Infrastructure.Models.Common;
    using Infrastructure.Models.Cases;

    public interface IWorkflowCasesService
    {
        Task<OperationDataResult<Paged<WorkflowCasesModel>>> Index(WorkflowCasesResponse request);

        Task<OperationResult> UpdateWorkflowCase(WorkflowCasesUpdateModel model);

        Task<OperationDataResult<WorkflowCasesUpdateModel>> Read(int id);

        Task<OperationDataResult<List<WorkflowPlacesModel>>> GetPlaces();

        Task<OperationResult> Delete(int id);

        Task<OperationDataResult<Stream>> DownloadEFormPdf(int caseId, string fileType);

        Task<FileStream> DownloadCasesAsXlsx();
    }
}