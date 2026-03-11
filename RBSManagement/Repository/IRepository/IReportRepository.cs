using RBSManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Repository.IRepository
{
    public interface IReportRepository
    {
        Task<ReportConfigDto> GetReportConfigAsync(int menuId);
        Task<List<ReportParameterDto>> GetReportParametersAsync(int menuId, string userId);
        Task<List<ControlItemDto>> GetControlDataAsync(decimal controlId, string parentValue, string searchText);
        Task<(List<Dictionary<string, object>> Data, int TotalCount, string ErrorMessage)> ExecuteDynamicReportAsync(
            int menuId, string parametersJson, string userId, int pageNumber, int pageSize,
            string sortColumn, string sortDirection);
        Task<(byte[] FileContent, string FileName, string ErrorMessage)> ExportReportDataAsync(
            int menuId, string parametersJson, string exportFormat, string userId);
        Task LogReportExecutionAsync(int menuId, string userId, string parametersJson,
            int rowCount, double executionTime, string status, string errorMessage = null);
        Task SaveUserPreferenceAsync(string userId, int menuId, string columnOrder,
            string columnWidths, string filters, int pageSize);
        Task<Dictionary<string, object>> GetUserPreferenceAsync(string userId, int menuId);

        // NEW METHODS FOR MENU
        Task<List<MenuDto>> GetMenuHierarchyAsync(int? moduleId = null, string userId = null);
        Task<List<ReportMenuDto>> GetReportMenusAsync(int? parentMenuId = null, string userId = null);
        Task<List<MenuCategoryDto>> GetMenuCategoriesAsync(string userId = null);


        // NEW MENU METHODS
        Task<List<ReportMenuDto>> GetRecentMenusAsync(string userId, int count = 5);
        Task<List<ReportMenuDto>> GetFavoriteMenusAsync(string userId);
        Task<(int ConnId, int IsDefault)> GetMenuConnectionInfoAsync(int menuId);

    }
}