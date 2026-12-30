// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Workflow.Pn.Services.WorkflowPnSettingsService
{
    using System.Threading.Tasks;
    using Infrastructure.Models.Settings;
    using Microting.eForm.Dto;
    using Microting.eFormApi.BasePn.Infrastructure.Models.API;

    public interface IWorkflowPnSettingsService
    {
        Task<OperationDataResult<WorkflowSettingsModel>> GetAllSettingsAsync();
        Task<OperationResult> AddSiteToSettingsAsync(int siteId);
        Task<OperationResult> RemoveSiteFromSettingsAsync(int siteId);
        Task<OperationResult> UpdateFolder(int folderId);
        Task<OperationResult> UpdateTaskFolder(int folderId);
    }
}