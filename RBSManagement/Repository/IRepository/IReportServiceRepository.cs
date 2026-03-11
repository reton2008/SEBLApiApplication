using RBSManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Repository.IRepository
{
    public interface IReportServiceRepository
    {
        Task<ReportConfigDto> GetReportConfigAsync(int menuId);
        Task<List<ReportParameterDto>> GetReportParametersAsync(int menuId, string userId = null);
        Task<List<ControlItemDto>> GetControlDataAsync(decimal controlId, string parentValue = null, string searchText = null);
        Task<ReportDataResponse> ExecuteReportAsync(ExecuteReportRequest request, string userId);
        Task<(byte[] FileContent, string FileName)> ExportReportAsync(int menuId, Dictionary<string, object> parameters, string exportFormat, string userId);
        Task SaveUserPreferenceAsync(string userId, int menuId, string columnOrder, string columnWidths, string filters, int pageSize);
        Task<Dictionary<string, object>> GetUserPreferenceAsync(string userId, int menuId);

        // NEW METHODS FOR MENU
        Task<List<MenuDto>> GetMenuHierarchyAsync(int? moduleId = null, string userId = null);
        Task<List<ReportMenuDto>> GetReportMenusAsync(int? parentMenuId = null, string userId = null);
        Task<List<MenuCategoryDto>> GetMenuCategoriesAsync(string userId = null);

        Task<List<ReportMenuDto>> GetRecentMenusAsync(string userId = null, int count = 5);
        Task<List<ReportMenuDto>> GetFavoriteMenusAsync(string userId = null);

    }
}