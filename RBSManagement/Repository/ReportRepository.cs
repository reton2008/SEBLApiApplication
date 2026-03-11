using CommonLibrary.Models;
using Dapper;
using DbConnection;
using DbConnection.ContextHelper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using RBSManagement.Models;
using RBSManagement.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Repository
{
    public class ReportRepository : IReportRepository
    {
        private readonly ILogger<ReportRepository> _logger;
        private readonly DatabaseContextReadOnly _dbConnection;
        private readonly AppSettings _appSettings;
        private readonly IConfiguration _configuration;
        //private readonly IDbConnection _db;

        public ReportRepository(
            IConfiguration configuration,
            ILogger<ReportRepository> logger,
            DatabaseContextReadOnly dbConnection,
            IOptions<AppSettings> appSettings
            /*IDbConnection db*/)
        {
            _configuration = configuration;
            _logger = logger;
            _dbConnection = dbConnection;
            _appSettings = appSettings.Value;
            //_db = db;
        }

        public async Task<ReportConfigDto> GetReportConfigAsync(int menuId)
        {
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_menu_id", OracleDbType.Int32, ParameterDirection.Input, menuId);
                param.Add("p_cursor", OracleDbType.RefCursor, ParameterDirection.Output);

                string query = _appSettings.DbPrefix + "PKG_DYNAMIC_REPORT.GetReportConfig";
                var resultSet = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                if (resultSet != null && resultSet.Any())
                {
                    var row = resultSet.First();
                    return new ReportConfigDto
                    {
                        MenuId = row.MENU_ID,
                        ConnId = row.CONN_ID,
                        ReportName = row.REPORT_NM,
                        ReportFileName = row.REPORT_FILE_NM,
                        StoredProcName = row.STORED_PROC_NM,
                        CommandTimeout = row.COMMAND_TIMEOUT ?? 30,
                        ReportType = row.REPORT_TYPE ?? "PROC",
                        OutputFormat = row.OUTPUT_FORMAT ?? "GRID",
                        ChartType = row.CHART_TYPE,
                        IsCached = row.IS_CACHED == 1,
                        CacheDuration = row.CACHE_DURATION,
                        MaxRows = Convert.ToInt64(row.MAX_ROWS ?? 10000),
                        IsExportable = row.IS_EXPORTABLE == 1,
                        ExportFormats = row.EXPORT_FORMATS ?? "PDF,EXCEL,CSV"
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting report config for menuId: {MenuId}", menuId);
                throw;
            }
        }

        public async Task<List<ReportParameterDto>> GetReportParametersAsync(int menuId, string userId)
        {
            var parameters = new List<ReportParameterDto>();

            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_menu_id", OracleDbType.Int32, ParameterDirection.Input, menuId);
                param.Add("p_user_id", OracleDbType.NVarchar2, ParameterDirection.Input, userId ?? (object)DBNull.Value);
                param.Add("p_cursor", OracleDbType.RefCursor, ParameterDirection.Output);

                string query = _appSettings.DbPrefix + "PKG_DYNAMIC_REPORT.GetReportParameters";
                var resultSet = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                if (resultSet != null)
                {
                    foreach (var row in resultSet)
                    {
                        var paramDto = new ReportParameterDto
                        {
                            MenuId = row.MENU_ID,
                            SlNo = row.SL_NO,
                            ParameterName = row.PARAMETER_NM,
                            ParameterCaption = row.PARAMETER_CAPTION,
                            ParameterDataType = row.PARAMETER_DATATYPE,
                            ParameterMaxLength = row.PARAMETER_MAXLENGTH,
                            DefaultValue = row.DEFAULT_VALUE,
                            ParameterUserAsist = row.PARAMETER_USER_ASIST,
                            IsMandatory = row.IS_MANDATORY == 1,
                            IsReadonly = row.IS_READONLY == 1,
                            IsVisible = row.IS_VISIBLE == 1,
                            ControlType = row.CONTROL_TYPE,
                            ControlId = Convert.ToInt64(row.CNTRL_ID),
                            ParamDependency = row.PARAM_DEPENDENCY,
                            ValidationRegex = row.VALIDATION_REGEX,
                            DependsOn = row.DEPENDS_ON,
                            ControlName = row.CNTRL_NM,
                            StoredProcName = row.STORED_PROC_NAME,
                            DataValueField = row.DATA_VALUE_FIELD,
                            DataTextField = row.DATA_TEXT_FIELD
                        };

                        parameters.Add(paramDto);
                    }
                }

                return parameters;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting report parameters for menuId: {MenuId}", menuId);
                throw;
            }
        }

        public async Task<List<ControlItemDto>> GetControlDataAsync(decimal controlId, string parentValue, string searchText)
        {
            var items = new List<ControlItemDto>();

            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_cntrl_id", OracleDbType.Int32, ParameterDirection.Input, controlId);
                param.Add("p_parent_value", OracleDbType.Varchar2, ParameterDirection.Input, parentValue ?? (object)DBNull.Value);
                param.Add("p_search_text", OracleDbType.Varchar2, ParameterDirection.Input, searchText ?? (object)DBNull.Value);
                param.Add("p_cursor", OracleDbType.RefCursor, ParameterDirection.Output);

                string query = _appSettings.DbPrefix + "PKG_DYNAMIC_REPORT.GetControlData";
                var resultSet = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                if (resultSet != null)
                {
                    foreach (var row in resultSet)
                    {
                        var item = new ControlItemDto
                        {
                            ItemValue = row.ITEM_VALUE,
                            ItemText = row.ITEM_TEXT,
                            EnableFlag = row.ENABLE_FLAG == 1,
                            ReportOrder = row.REPORT_ORDER
                        };

                        items.Add(item);
                    }
                }

                return items;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting control data for controlId: {ControlId}", controlId);
                throw;
            }
        }

    public async Task<(List<Dictionary<string, object>> Data, int TotalCount, string ErrorMessage)>
    ExecuteDynamicReportAsync(int menuId, string parametersJson, string userId,
    int pageNumber, int pageSize, string sortColumn, string sortDirection)
        {
            var data = new List<Dictionary<string, object>>();
            int totalCount = 0;
            string errorMessage = null;

            try
            {
                _logger.LogInformation($"Executing dynamic report - MenuId: {menuId}, UserId: {userId}");
                _logger.LogInformation($"Parameters JSON: {parametersJson?.Substring(0, Math.Min(200, parametersJson?.Length ?? 0))}");

                var param = new OracleDynamicParameters();
                param.Add("p_menu_id", OracleDbType.Int32, ParameterDirection.Input, menuId);
                param.Add("p_parameters", OracleDbType.Clob, ParameterDirection.Input,
                          string.IsNullOrEmpty(parametersJson) ? (object)DBNull.Value : parametersJson);
                param.Add("p_user_id", OracleDbType.NVarchar2, ParameterDirection.Input, userId);
                param.Add("p_page_number", OracleDbType.Int32, ParameterDirection.Input, pageNumber);
                param.Add("p_page_size", OracleDbType.Int32, ParameterDirection.Input, pageSize);
                param.Add("p_sort_column", OracleDbType.NVarchar2, ParameterDirection.Input,
                    string.IsNullOrEmpty(sortColumn) ? (object)DBNull.Value : sortColumn);
                param.Add("p_sort_direction", OracleDbType.NVarchar2, ParameterDirection.Input,
                          string.IsNullOrEmpty(sortDirection) ? "ASC" : sortDirection);
                param.Add("p_cursor", OracleDbType.RefCursor, ParameterDirection.Output);
                param.Add("p_total_count", OracleDbType.Int32, ParameterDirection.Output);
                param.Add("p_error_message", OracleDbType.NVarchar2, ParameterDirection.Output, size: 4000);

                string query = _appSettings.DbPrefix + "PKG_DYNAMIC_REPORT.ExecuteDynamicReport";

                _logger.LogInformation($"Calling stored procedure: {query}");

                // Execute stored procedure
                var resultSet = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                // Get error message if any
                errorMessage = param.Get<string>("p_error_message");
                if (!string.IsNullOrWhiteSpace(errorMessage) &&
                !errorMessage.Equals("null", StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogError($"Report execution failed: {errorMessage}");
                    throw new ApplicationException($"Report execution failed: {errorMessage}");
                }

                // Get total count
                totalCount = param.Get<int>("p_total_count");

                // Process data
                if (resultSet != null)
                {
                    _logger.LogInformation($"Processing {resultSet.Count} rows from result set");

                    foreach (var row in resultSet)
                    {
                        var dict = new Dictionary<string, object>();
                        var rowDict = (IDictionary<string, object>)row;

                        foreach (var kvp in rowDict)
                        {
                            // Handle Oracle specific types
                            if (kvp.Value is Oracle.ManagedDataAccess.Types.OracleDate oracleDate)
                            {
                                dict[kvp.Key] = oracleDate.Value;
                            }
                            else if (kvp.Value is OracleDecimal oracleDecimal)
                            {
                                dict[kvp.Key] = oracleDecimal.Value;
                            }
                            else
                            {
                                dict[kvp.Key] = kvp.Value;
                            }
                        }

                        data.Add(dict);
                    }
                }

                _logger.LogInformation($"Execution completed successfully. Total count: {totalCount}, Data rows: {data.Count}");
                return (data, totalCount, errorMessage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error executing dynamic report for menuId: {menuId}");
                return (data, totalCount, $"Database Error: {ex.Message}");
            }
        }

        public async Task<(byte[] FileContent, string FileName, string ErrorMessage)>
            ExportReportDataAsync(int menuId, string parametersJson, string exportFormat, string userId)
        {
            byte[] fileContent = null;
            string fileName = null;
            string errorMessage = null;

            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_menu_id", OracleDbType.Int32, ParameterDirection.Input, menuId);
                param.Add("p_parameters", OracleDbType.Clob, ParameterDirection.Input, parametersJson);
                param.Add("p_export_format", OracleDbType.NVarchar2, ParameterDirection.Input, exportFormat);
                param.Add("p_user_id", OracleDbType.NVarchar2, ParameterDirection.Input, userId);
                param.Add("p_file_content", OracleDbType.Blob, ParameterDirection.Output);
                param.Add("p_file_name", OracleDbType.NVarchar2, ParameterDirection.Output, size: 200);
                param.Add("p_error_message", OracleDbType.NVarchar2, ParameterDirection.Output, size: 4000);

                string query = _appSettings.DbPrefix + "PKG_DYNAMIC_REPORT.ExportReportData";

                // Execute stored procedure
                _dbConnection.Db.Execute(query, param, commandType: CommandType.StoredProcedure);

                // Get results
                errorMessage = param.Get<string>("p_error_message");

                if (string.IsNullOrEmpty(errorMessage))
                {
                    fileName = param.Get<string>("p_file_name");
                    fileContent = param.Get<byte[]>("p_file_content");
                }

                return (fileContent, fileName, errorMessage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting report for menuId: {MenuId}", menuId);
                return (fileContent, fileName, ex.Message);
            }
        }

        public async Task LogReportExecutionAsync(int menuId, string userId, string parametersJson,
            int rowCount, double executionTime, string status, string errorMessage = null)
        {
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_menu_id", OracleDbType.Int32, ParameterDirection.Input, menuId);
                param.Add("p_user_id", OracleDbType.NVarchar2, ParameterDirection.Input, userId);
                param.Add("p_parameters", OracleDbType.Clob, ParameterDirection.Input, parametersJson ?? (object)DBNull.Value);
                param.Add("p_row_count", OracleDbType.Int32, ParameterDirection.Input, rowCount);
                param.Add("p_execution_time", OracleDbType.Double, ParameterDirection.Input, executionTime);
                param.Add("p_status", OracleDbType.NVarchar2, ParameterDirection.Input, status);
                param.Add("p_error_message", OracleDbType.Clob, ParameterDirection.Input, errorMessage ?? (object)DBNull.Value);

                string query = _appSettings.DbPrefix + "PKG_DYNAMIC_REPORT.LogReportExecution";

                _dbConnection.Db.Execute(query, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging report execution for menuId: {MenuId}", menuId);
                // Don't throw - logging failure shouldn't break main flow
            }
        }

        public async Task SaveUserPreferenceAsync(string userId, int menuId, string columnOrder,
            string columnWidths, string filters, int pageSize)
        {
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_user_id", OracleDbType.NVarchar2, ParameterDirection.Input, userId);
                param.Add("p_menu_id", OracleDbType.Int32, ParameterDirection.Input, menuId);
                param.Add("p_column_order", OracleDbType.Clob, ParameterDirection.Input, columnOrder ?? (object)DBNull.Value);
                param.Add("p_column_widths", OracleDbType.Clob, ParameterDirection.Input, columnWidths ?? (object)DBNull.Value);
                param.Add("p_filters", OracleDbType.Clob, ParameterDirection.Input, filters ?? (object)DBNull.Value);
                param.Add("p_page_size", OracleDbType.Int32, ParameterDirection.Input, pageSize);

                string query = _appSettings.DbPrefix + "PKG_DYNAMIC_REPORT.SaveUserPreference";

                _dbConnection.Db.Execute(query, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving user preference for userId: {UserId}, menuId: {MenuId}", userId, menuId);
                throw;
            }
        }

        public async Task<Dictionary<string, object>> GetUserPreferenceAsync(string userId, int menuId)
        {
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_user_id", OracleDbType.NVarchar2, ParameterDirection.Input, userId);
                param.Add("p_menu_id", OracleDbType.Int32, ParameterDirection.Input, menuId);
                param.Add("p_cursor", OracleDbType.RefCursor, ParameterDirection.Output);

                string query = _appSettings.DbPrefix + "PKG_DYNAMIC_REPORT.GetUserPreference";
                var resultSet = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                if (resultSet != null && resultSet.Any())
                {
                    var row = resultSet.First();
                    return new Dictionary<string, object>
                    {
                        ["UserId"] = row.USER_ID,
                        ["MenuId"] = row.MENU_ID,
                        ["ColumnOrder"] = row.COLUMN_ORDER,
                        ["ColumnWidths"] = row.COLUMN_WIDTHS,
                        ["Filters"] = row.FILTERS,
                        ["PageSize"] = row.PAGE_SIZE,
                        ["LastAccessed"] = row.LAST_ACCESSED
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user preference for userId: {UserId}, menuId: {MenuId}", userId, menuId);
                throw;
            }
        }

        public async Task<List<MenuDto>> GetMenuHierarchyAsync(int? moduleId = null, string userId = null)
        {
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("p_module_id", OracleDbType.Int32, ParameterDirection.Input,
                    moduleId.HasValue ? moduleId.Value : (object)DBNull.Value);
                param.Add("p_user_id", OracleDbType.NVarchar2, ParameterDirection.Input,
                    string.IsNullOrEmpty(userId) ? (object)DBNull.Value : userId);
                param.Add("p_cursor", OracleDbType.RefCursor, ParameterDirection.Output);

                string query = _appSettings.DbPrefix + "PKG_DYNAMIC_REPORT.GetMenuHierarchy";
                var resultSet = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                var menus = new List<MenuDto>();
                var menuDict = new Dictionary<int, MenuDto>();

                if (resultSet != null)
                {
                    foreach (var row in resultSet)
                    {
                        var menu = new MenuDto
                        {
                            MenuId = row.MENU_ID,
                            MenuTitle = row.MENU_TITLE,
                            ParentMenuId = row.PARENT_MENU_ID,
                            NavigateUrl = row.NAVIGATE_URL,
                            ImageUrl = row.IMAGE_URL,
                            ReportOrder = row.REPORT_ORDER,
                            ModuleId = row.MODULE_ID,
                            MenuType = row.MENU_TYPE,
                            IsActive = row.IS_ACTIVE == 1,
                            ChildCount = row.CHILD_COUNT,
                            HasReport = row.HAS_REPORT == 1
                        };

                        menuDict[menu.MenuId] = menu;

                        if (menu.ParentMenuId == 0)
                        {
                            menus.Add(menu);
                        }
                    }

                    // Build hierarchy
                    foreach (var menu in menuDict.Values)
                    {
                        if (menu.ParentMenuId > 0 && menuDict.ContainsKey(menu.ParentMenuId))
                        {
                            if (menuDict[menu.ParentMenuId].Children == null)
                                menuDict[menu.ParentMenuId].Children = new List<MenuDto>();

                            menuDict[menu.ParentMenuId].Children.Add(menu);
                        }
                    }

                    // Sort children by report order
                    foreach (var menu in menuDict.Values)
                    {
                        if (menu.Children != null && menu.Children.Any())
                        {
                            menu.Children = menu.Children.OrderBy(c => c.ReportOrder).ToList();
                        }
                    }
                }

                return menus.OrderBy(m => m.ReportOrder).ToList();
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
                var param = new OracleDynamicParameters();
                param.Add("p_parent_menu_id", OracleDbType.Int32, ParameterDirection.Input,
                    parentMenuId.HasValue ? parentMenuId.Value : (object)DBNull.Value);
                param.Add("p_user_id", OracleDbType.NVarchar2, ParameterDirection.Input,
                    string.IsNullOrEmpty(userId) ? (object)DBNull.Value : userId);
                param.Add("p_cursor", OracleDbType.RefCursor, ParameterDirection.Output);

                string query = _appSettings.DbPrefix + "PKG_DYNAMIC_REPORT.GetReportMenu";
                var resultSet = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                var reportMenus = new List<ReportMenuDto>();

                if (resultSet != null)
                {
                    foreach (var row in resultSet)
                    {
                        var reportMenu = new ReportMenuDto
                        {
                            MenuId = row.MENU_ID,
                            MenuTitle = row.MENU_TITLE,
                            NavigateUrl = row.NAVIGATE_URL,
                            ImageUrl = row.IMAGE_URL,
                            ReportName = row.REPORT_NM,
                            ReportType = row.REPORT_TYPE,
                            OutputFormat = row.OUTPUT_FORMAT
                        };

                        reportMenus.Add(reportMenu);
                    }
                }

                return reportMenus.OrderBy(r => r.MenuTitle).ToList();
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
                // Get all report menus with parent menu id = 0 (root categories)
                var reportMenus = await GetReportMenusAsync(0, userId);

                // Group by module or create categories based on report type
                var categories = new List<MenuCategoryDto>();

                // Create categories based on report type
                var reportTypes = reportMenus.GroupBy(r => r.ReportType?.ToUpper() ?? "OTHER")
                                            .Select(g => new
                                            {
                                                Type = g.Key,
                                                Reports = g.ToList(),
                                                Count = g.Count()
                                            })
                                            .OrderByDescending(g => g.Count)
                                            .ToList();

                int categoryId = 1;
                foreach (var typeGroup in reportTypes)
                {
                    var category = new MenuCategoryDto
                    {
                        CategoryId = categoryId++,
                        CategoryName = GetCategoryName(typeGroup.Type),
                        Icon = GetCategoryIcon(typeGroup.Type),
                        DisplayOrder = categoryId,
                        IsActive = true,
                        Reports = typeGroup.Reports
                    };

                    categories.Add(category);
                }

                return categories.OrderBy(c => c.DisplayOrder).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting menu categories");
                throw;
            }
        }

        private string GetCategoryName(string reportType)
        {
            return reportType switch
            {
                "PROC" => "Stored Procedure Reports",
                "FILE" => "File Based Reports",
                "QUERY" => "Direct Query Reports",
                "CHART" => "Chart Reports",
                "GRID" => "Grid Reports",
                "BOTH" => "Combined Reports",
                _ => "Other Reports"
            };
        }

        private string GetCategoryIcon(string reportType)
        {
            return reportType switch
            {
                "PROC" => "pi pi-database",
                "FILE" => "pi pi-file",
                "QUERY" => "pi pi-code",
                "CHART" => "pi pi-chart-bar",
                "GRID" => "pi pi-table",
                "BOTH" => "pi pi-chart-line",
                _ => "pi pi-file-o"
            };
        }

        public async Task<List<ReportMenuDto>> GetRecentMenusAsync(string userId, int count = 5)
        {
            try
            {
                if (string.IsNullOrEmpty(userId))
                {
                    // If no user, return empty list
                    return new List<ReportMenuDto>();
                }

                // Query execution log to get recently accessed reports
                var sql = @"
                    SELECT DISTINCT m.menu_id, m.menu_title, m.navigate_url, m.image_url,
                           c.report_nm, c.report_type, c.output_format
                    FROM CPOINT_RPT_EXECUTION_LOG l
                    INNER JOIN CPOINT_RPT_MENU_MASTER m ON l.menu_id = m.menu_id
                    LEFT JOIN CPOINT_RPT_CONFIG_MAST c ON m.menu_id = c.menu_id
                    WHERE l.user_id = :userId 
                      AND l.status = 'SUCCESS'
                      AND m.is_active = 1
                    ORDER BY l.execution_date DESC
                    FETCH FIRST :count ROWS ONLY";

                var parameters = new
                {
                    userId,
                    count
                };

                var resultSet = await _dbConnection.Db.QueryAsync(sql, parameters);

                var recentMenus = new List<ReportMenuDto>();

                foreach (var row in resultSet)
                {
                    var reportMenu = new ReportMenuDto
                    {
                        MenuId = row.MENU_ID,
                        MenuTitle = row.MENU_TITLE,
                        NavigateUrl = row.NAVIGATE_URL,
                        ImageUrl = row.IMAGE_URL,
                        ReportName = row.REPORT_NM,
                        ReportType = row.REPORT_TYPE,
                        OutputFormat = row.OUTPUT_FORMAT
                    };

                    recentMenus.Add(reportMenu);
                }

                // If no recent menus found, return some default reports
                if (!recentMenus.Any())
                {
                    return await GetDefaultRecentMenus(count);
                }

                return recentMenus;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting recent menus for user: {UserId}", userId);
                // Fallback to default recent menus
                return await GetDefaultRecentMenus(count);
            }
        }

        public async Task<List<ReportMenuDto>> GetFavoriteMenusAsync(string userId)
        {
            try
            {
                if (string.IsNullOrEmpty(userId))
                {
                    return new List<ReportMenuDto>();
                }

                // Query user preferences for favorite reports
                // This is a simplified implementation - you might have a separate favorites table
                var sql = @"
                    SELECT m.menu_id, m.menu_title, m.navigate_url, m.image_url,
                           c.report_nm, c.report_type, c.output_format
                    FROM CPOINT_USER_RPT_PREFERENCE p
                    INNER JOIN CPOINT_RPT_MENU_MASTER m ON p.menu_id = m.menu_id
                    LEFT JOIN CPOINT_RPT_CONFIG_MAST c ON m.menu_id = c.menu_id
                    WHERE p.user_id = :userId 
                      AND m.is_active = 1
                    ORDER BY p.last_accessed DESC
                    FETCH FIRST 10 ROWS ONLY";

                var parameters = new { userId };

                var resultSet = await _dbConnection.Db.QueryAsync(sql, parameters);

                var favoriteMenus = new List<ReportMenuDto>();

                foreach (var row in resultSet)
                {
                    var reportMenu = new ReportMenuDto
                    {
                        MenuId = row.MENU_ID,
                        MenuTitle = row.MENU_TITLE,
                        NavigateUrl = row.NAVIGATE_URL,
                        ImageUrl = row.IMAGE_URL,
                        ReportName = row.REPORT_NM,
                        ReportType = row.REPORT_TYPE,
                        OutputFormat = row.OUTPUT_FORMAT
                    };

                    favoriteMenus.Add(reportMenu);
                }

                // If no favorites found, return some default reports
                if (!favoriteMenus.Any())
                {
                    return await GetDefaultFavoriteMenus();
                }

                return favoriteMenus;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting favorite menus for user: {UserId}", userId);
                // Fallback to default favorites
                return await GetDefaultFavoriteMenus();
            }
        }

        private async Task<List<ReportMenuDto>> GetDefaultRecentMenus(int count)
        {
            // Return first 'count' active reports as default recent
            var allMenus = await GetReportMenusAsync(0, null);
            return allMenus.Take(count).ToList();
        }

        private async Task<List<ReportMenuDto>> GetDefaultFavoriteMenus()
        {
            // Return first 3 active reports as default favorites
            var allMenus = await GetReportMenusAsync(0, null);
            return allMenus.Take(3).ToList();
        }
        public async Task<(int ConnId, int IsDefault)> GetMenuConnectionInfoAsync(int menuId)
        {
            var result = await _dbConnection.Db.QueryFirstOrDefaultAsync<dynamic>(
                "SELECT T.CONN_ID, C.IS_DEFAULT FROM CPOINT_RPT_CONFIG_MAST T, CPOINT_RPT_DB_CONN C WHERE T.CONN_ID = C.CONNECTION_ID AND MENU_ID = :id",
                new { id = menuId });

            return (result.CONN_ID, result.IS_DEFAULT);
        }
    }
}