using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RBSManagement.Models;
using RBSManagement.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json; // This causes the conflict with Newtonsoft.Json.JsonSerializer
using System.Threading.Tasks;

namespace RBSManagement.Repository
{
    public class ReportService : IReportServiceRepository
    {
        private readonly IReportRepository _repository;
        private readonly ILogger<ReportService> _logger;
        private readonly IMultiDbReportExecutor _multiDbExecutor;


        public ReportService(IReportRepository repository, ILogger<ReportService> logger, IMultiDbReportExecutor multiDbExecutor)
        {
            _repository = repository;
            _logger = logger;
            _multiDbExecutor = multiDbExecutor;
        }

        public async Task<ReportConfigDto> GetReportConfigAsync(int menuId)
        {
            try
            {
                var config = await _repository.GetReportConfigAsync(menuId);
                return config;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting report config for menuId: {MenuId}", menuId);
                throw;
            }
        }

        public async Task<List<ReportParameterDto>> GetReportParametersAsync(int menuId, string userId = null)
        {
            try
            {
                var parameters = await _repository.GetReportParametersAsync(menuId, userId);

                // Get control data for dropdown parameters
                foreach (var param in parameters)
                {
                    if (param.ControlId.HasValue && param.ControlType == "DROPDOWN")
                    {
                        param.ControlItems = await GetControlDataAsync(param.ControlId.Value);
                    }
                }

                return parameters;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting parameters for menuId: {MenuId}", menuId);
                throw;
            }
        }

        public async Task<List<ControlItemDto>> GetControlDataAsync(decimal controlId, string parentValue = null, string searchText = null)
        {
            try
            {
                var items = await _repository.GetControlDataAsync(controlId, parentValue, searchText);
                return items;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting control data for controlId: {ControlId}", controlId);
                throw;
            }
        }

        public async Task<ReportDataResponse> ExecuteReportAsync(
            ExecuteReportRequest request,
            string userId)
        {
            try
            {
                var startTime = DateTime.UtcNow;

                if (request.Parameters == null)
                    request.Parameters = new Dictionary<string, object>();

                var parametersJson = System.Text.Json.JsonSerializer.Serialize(new
                {
                    parameters = request.Parameters
                });

                // 🔥 NEW PART: Detect DB Type
                var menuInfo = await _repository.GetMenuConnectionInfoAsync(request.MenuId);

                ReportDataResponse result;

                if (menuInfo.IsDefault == 1)
                {
                    // ✅ OLD ORACLE PACKAGE EXECUTION
                    var oracleResult = await _repository.ExecuteDynamicReportAsync(
                        request.MenuId,
                        parametersJson,
                        userId,
                        request.PageNumber,
                        request.PageSize,
                        request.SortColumn,
                        request.SortDirection
                    );
                    if (!string.IsNullOrWhiteSpace(oracleResult.ErrorMessage) && !oracleResult.ErrorMessage.Equals("null", StringComparison.OrdinalIgnoreCase))
                    {
                        _logger.LogError($"Report execution failed: {oracleResult.ErrorMessage}");
                        throw new ApplicationException($"Report execution failed: {oracleResult.ErrorMessage}");
                    }
                    //if (!string.IsNullOrWhiteSpace(oracleResult.ErrorMessage))
                    //    throw new ApplicationException(oracleResult.ErrorMessage);

                    result = new ReportDataResponse
                    {
                        Data = oracleResult.Data,
                        TotalCount = oracleResult.TotalCount,
                        PageNumber = request.PageNumber,
                        PageSize = request.PageSize
                    };
                }
                else
                {
                    // ✅ NEW EXTERNAL DB EXECUTION
                    result = await _multiDbExecutor.ExecuteExternalReportAsync(
                        request.MenuId,
                        parametersJson,
                        userId,
                        request.PageNumber,
                        request.PageSize,
                        request.SortColumn,
                        request.SortDirection);
                }

                var executionTime = (DateTime.UtcNow - startTime).TotalMilliseconds;

                await _repository.LogReportExecutionAsync(
                    request.MenuId,
                    userId,
                    parametersJson,
                    result.Data.Count,
                    executionTime,
                    "SUCCESS"
                );

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing report");

                await _repository.LogReportExecutionAsync(
                    request.MenuId,
                    userId,
                    "",
                    0,
                    0,
                    "ERROR",
                    ex.Message
                );

                throw;
            }
        }

        public async Task<(byte[] FileContent, string FileName)> ExportReportAsync(
            int menuId,
            Dictionary<string, object> parameters,
            string exportFormat,
            string userId)
        {
            try
            {
                var parametersJson = System.Text.Json.JsonSerializer.Serialize(parameters, new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
                    WriteIndented = false
                });

                var result = await _repository.ExportReportDataAsync(
                    menuId, parametersJson, exportFormat, userId);

                if (!string.IsNullOrEmpty(result.ErrorMessage))
                {
                    throw new ApplicationException($"Export failed: {result.ErrorMessage}");
                }

                return (result.FileContent, result.FileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting report for menuId: {MenuId}", menuId);
                throw;
            }
        }

        public async Task SaveUserPreferenceAsync(string userId, int menuId, string columnOrder, string columnWidths, string filters, int pageSize)
        {
            try
            {
                await _repository.SaveUserPreferenceAsync(userId, menuId, columnOrder, columnWidths, filters, pageSize);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving user preference for user: {UserId}, menu: {MenuId}", userId, menuId);
                throw;
            }
        }

        public async Task<Dictionary<string, object>> GetUserPreferenceAsync(string userId, int menuId)
        {
            try
            {
                return await _repository.GetUserPreferenceAsync(userId, menuId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user preference for user: {UserId}, menu: {MenuId}", userId, menuId);
                throw;
            }
        }

        public async Task<List<MenuDto>> GetMenuHierarchyAsync(int? moduleId = null, string userId = null)
        {
            try
            {
                return await _repository.GetMenuHierarchyAsync(moduleId, userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting menu hierarchy");
                throw;
            }
        }

        public async Task<List<ReportMenuDto>> GetReportMenusAsync(int? parentMenuId = null, string userId = null)
        {
            try
            {
                return await _repository.GetReportMenusAsync(parentMenuId, userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting report menus");
                throw;
            }
        }

        public async Task<List<MenuCategoryDto>> GetMenuCategoriesAsync(string userId = null)
        {
            try
            {
                return await _repository.GetMenuCategoriesAsync(userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting menu categories");
                throw;
            }
        }


        public async Task<List<ReportMenuDto>> GetRecentMenusAsync(string userId = null, int count = 5)
        {
            try
            {
                if (string.IsNullOrEmpty(userId))
                {
                    // Default user for demo
                    userId = "system";
                }

                return await _repository.GetRecentMenusAsync(userId, count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting recent menus");
                // Return empty list on error
                return new List<ReportMenuDto>();
            }
        }

        public async Task<List<ReportMenuDto>> GetFavoriteMenusAsync(string userId = null)
        {
            try
            {
                if (string.IsNullOrEmpty(userId))
                {
                    // Default user for demo
                    userId = "system";
                }

                return await _repository.GetFavoriteMenusAsync(userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting favorite menus");
                // Return empty list on error
                return new List<ReportMenuDto>();
            }
        }
    }
}