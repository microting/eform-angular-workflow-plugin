// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Workflow.Pn.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microting.eFormApi.BasePn.Infrastructure.Database.Entities;
    using Microting.eFormApi.BasePn.Infrastructure.Models.API;
    using System.Threading.Tasks;
    using Infrastructure.Models.Settings;
    using Microting.eForm.Dto;
    using Services.WorkflowPnSettingsService;

    public class WorkflowSettingController : Controller
    {
        private readonly IWorkflowPnSettingsService _workflowPnSettingsService;

        public WorkflowSettingController(IWorkflowPnSettingsService workflowPnSettingsService)
        {
            _workflowPnSettingsService = workflowPnSettingsService;
        }

        [HttpGet]
        [Authorize(Roles = EformRole.Admin)]
        [Route("api/workflow-pn/settings")]
        public async Task<OperationDataResult<WorkflowSettingsModel>> GetSettings()
        {
            return await _workflowPnSettingsService.GetAllSettingsAsync();
        }

        [HttpPost("api/workflow-pn/settings/sites")]
        public async Task<OperationResult> PostSiteToSettings([FromBody]int siteId)
        {
            return await _workflowPnSettingsService.AddSiteToSettingsAsync(siteId);
        }

        [HttpPost("api/workflow-pn/settings/folder")]
        public async Task<OperationResult> UpdateFolder([FromBody] int folderId)
        {
            return await _workflowPnSettingsService.UpdateFolder(folderId);
        }

        [HttpPost("api/workflow-pn/settings/tasksfolder")]
        public async Task<OperationResult> UpdateTaskFolder([FromBody] int folderId)
        {
            return await _workflowPnSettingsService.UpdateTaskFolder(folderId);
        }

        [HttpDelete("api/workflow-pn/settings/sites/{siteId}")]
        public async Task<OperationResult> DeleteSiteFromSettingsAsync(int siteId)
        {
            return await _workflowPnSettingsService.RemoveSiteFromSettingsAsync(siteId);
        }
    }
}