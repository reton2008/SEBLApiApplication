using Microsoft.AspNetCore.Mvc;
using RBSManagement;
using RBSManagement.Models;
using RBSManagement.Repository;
using RBSManagement.Repository.IRepository;
using System.Security.Claims;

namespace SeblApiApplication.Controllers.RBS
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class ReportController : ControllerBase
    {
        private readonly IReportServiceRepository _reportService;
        private readonly ILogger<ReportController> _logger;

        public ReportController(IReportServiceRepository reportService, ILogger<ReportController> logger)
        {
            _reportService = reportService;
            _logger = logger;
        }

        [HttpGet("menus")]
        public async Task<IActionResult> GetReportMenus([FromQuery] int? parentMenuId = null)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";
                var menus = await _reportService.GetReportMenusAsync(parentMenuId, userId);

                return Ok(ApiResponse<List<ReportMenuDto>>.SuccessResult(menus, $"Found {menus.Count} reports"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting report menus");
                return StatusCode(500, ApiResponse.ErrorResult("Failed to load report menus"));
            }
        }

        /// <summary>
        /// Get reports grouped by categories
        /// </summary>
        /// <returns>List of menu categories with reports</returns>
        [HttpGet("menu-categories")]
        public async Task<IActionResult> GetMenuCategories()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";
                var categories = await _reportService.GetMenuCategoriesAsync(userId);

                int totalReports = categories.Sum(c => c.Reports?.Count ?? 0);
                return Ok(ApiResponse<List<MenuCategoryDto>>.SuccessResult(categories, $"{totalReports} reports in {categories.Count} categories"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting menu categories");
                return StatusCode(500, ApiResponse.ErrorResult("Failed to load menu categories"));
            }
        }

        /// <summary>
        /// Get recently accessed reports
        /// </summary>
        /// <param name="count">Number of recent reports to return (default: 5)</param>
        /// <returns>List of recently accessed reports</returns>
        [HttpGet("recent-menus")]
        public async Task<IActionResult> GetRecentMenus([FromQuery] int count = 5)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";
                var recentMenus = await _reportService.GetRecentMenusAsync(userId, count);

                return Ok(ApiResponse<List<ReportMenuDto>>.SuccessResult(recentMenus, $"Found {recentMenus.Count} recent reports"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting recent menus");
                return StatusCode(500, ApiResponse.ErrorResult("Failed to load recent reports"));
            }
        }

        /// <summary>
        /// Get favorite reports
        /// </summary>
        /// <returns>List of favorite reports</returns>
        [HttpGet("favorite-menus")]
        public async Task<IActionResult> GetFavoriteMenus()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";
                var favoriteMenus = await _reportService.GetFavoriteMenusAsync(userId);

                return Ok(ApiResponse<List<ReportMenuDto>>.SuccessResult(favoriteMenus, $"Found {favoriteMenus.Count} favorite reports"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting favorite menus");
                return StatusCode(500, ApiResponse.ErrorResult("Failed to load favorite reports"));
            }
        }

        /// <summary>
        /// Get all reports (flat list without categories)
        /// </summary>
        /// <returns>List of all available reports</returns>
        [HttpGet("all-menus")]
        public async Task<IActionResult> GetAllMenus()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";
                var allMenus = await _reportService.GetReportMenusAsync(null, userId);

                return Ok(ApiResponse<List<ReportMenuDto>>.SuccessResult(allMenus, $"Total {allMenus.Count} reports available"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all menus");
                return StatusCode(500, ApiResponse.ErrorResult("Failed to load reports"));
            }
        }

        /// <summary>
        /// Search reports by keyword
        /// </summary>
        /// <param name="search">Search keyword</param>
        /// <returns>Filtered list of reports</returns>
        [HttpGet("search-menus")]
        public async Task<IActionResult> SearchMenus([FromQuery] string search)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(search))
                {
                    return BadRequest(ApiResponse.ErrorResult("Search term is required"));
                }

                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";
                var allMenus = await _reportService.GetReportMenusAsync(null, userId);

                // Simple search logic - can be enhanced
                var searchTerm = search.ToLower();
                var filteredMenus = allMenus.Where(m =>
                    (m.MenuTitle?.ToLower().Contains(searchTerm) ?? false) ||
                    (m.ReportName?.ToLower().Contains(searchTerm) ?? false) ||
                    (m.ReportType?.ToLower().Contains(searchTerm) ?? false)
                ).ToList();

                return Ok(ApiResponse<List<ReportMenuDto>>.SuccessResult(filteredMenus, $"Found {filteredMenus.Count} matching reports"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching menus");
                return StatusCode(500, ApiResponse.ErrorResult("Failed to search reports"));
            }
        }

        /// <summary>
        /// Get report statistics
        /// </summary>
        /// <returns>Report statistics</returns>
        [HttpGet("menu-stats")]
        public async Task<IActionResult> GetMenuStats()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";
                var allMenus = await _reportService.GetReportMenusAsync(null, userId);

                var stats = new
                {
                    TotalReports = allMenus.Count,
                    ByType = allMenus.GroupBy(m => m.ReportType ?? "Unknown")
                                     .Select(g => new
                                     {
                                         Type = g.Key,
                                         Count = g.Count(),
                                         Percentage = allMenus.Count > 0 ? Math.Round((double)g.Count() / allMenus.Count * 100, 1) : 0
                                     })
                                     .OrderByDescending(x => x.Count)
                                     .ToList(),
                    LastUpdated = DateTime.UtcNow
                };

                return Ok(ApiResponse<object>.SuccessResult(stats, "Report statistics"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting menu stats");
                return StatusCode(500, ApiResponse.ErrorResult("Failed to load statistics"));
            }
        }


        [HttpGet("config/{menuId}")]
        public async Task<IActionResult> GetReportConfig(int menuId)
        {
            try
            {
                var config = await _reportService.GetReportConfigAsync(menuId);
                return Ok(ApiResponse<ReportConfigDto>.SuccessResult(config));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting report config for menuId: {MenuId}", menuId);
                return StatusCode(500, ApiResponse.ErrorResult("Internal server error"));
            }
        }

        [HttpGet("parameters/{menuId}")]
        public async Task<IActionResult> GetReportParameters(int menuId)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "atikur.rahaman";
                var parameters = await _reportService.GetReportParametersAsync(menuId, userId);
                return Ok(ApiResponse<List<ReportParameterDto>>.SuccessResult(parameters));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting parameters for menuId: {MenuId}", menuId);
                return StatusCode(500, ApiResponse.ErrorResult("Internal server error"));
            }
        }

        [HttpGet("control-data/{controlId}")]
        public async Task<IActionResult> GetControlData(int controlId, [FromQuery] string parentValue = null, [FromQuery] string search = null)
        {
            try
            {
                var items = await _reportService.GetControlDataAsync(controlId, parentValue, search);
                return Ok(ApiResponse<List<ControlItemDto>>.SuccessResult(items));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting control data for controlId: {ControlId}", controlId);
                return StatusCode(500, ApiResponse.ErrorResult("Internal server error"));
            }
        }

        [HttpPost("execute")]
        public async Task<IActionResult> ExecuteReport([FromBody] ExecuteReportRequest request)
        {
            try
            {
                // Validate request
                if (request == null)
                    return BadRequest(ApiResponse.ErrorResult("Request cannot be null"));

                if (request.MenuId <= 0)
                    return BadRequest(ApiResponse.ErrorResult("Invalid menu ID"));

                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "atikur.rahaman";
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(ApiResponse.ErrorResult("User not authenticated"));

                _logger.LogInformation($"ExecuteReport called - MenuId: {request.MenuId}, User: {userId}");
                _logger.LogInformation($"Parameters count: {request.Parameters?.Count ?? 0}");

                if (request.Parameters != null)
                {
                    foreach (var param in request.Parameters)
                    {
                        _logger.LogInformation($"Parameter: {param.Key} = {param.Value}");
                    }
                }

                var result = await _reportService.ExecuteReportAsync(request, userId);

                return Ok(new ApiResponse<ReportDataResponse>
                {
                    Success = true,
                    Message = "Report executed successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error executing report for menuId: {request?.MenuId}");
                return StatusCode(500, new ApiResponse
                {
                    Success = false,
                    Message = $"Execution failed: {ex.Message}",
                    Errors = new List<string> { ex.InnerException?.Message }
                });
            }
        }

        [HttpPost("preferences/{menuId}")]
        public async Task<IActionResult> SaveUserPreferences(int menuId, [FromBody] UserPreferenceRequest request)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "atikur.rahaman";
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(ApiResponse.ErrorResult("User not authenticated"));

                await _reportService.SaveUserPreferenceAsync(
                    userId,
                    menuId,
                    request.ColumnOrder,
                    request.ColumnWidths,
                    request.Filters,
                    request.PageSize
                );

                return Ok(ApiResponse.SuccessResult("Preferences saved successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving preferences for menuId: {MenuId}", menuId);
                return StatusCode(500, ApiResponse.ErrorResult("Failed to save preferences"));
            }
        }

        [HttpGet("preferences/{menuId}")]
        public async Task<IActionResult> GetUserPreferences(int menuId)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "atikur.rahaman";
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(ApiResponse.ErrorResult("User not authenticated"));

                var preferences = await _reportService.GetUserPreferenceAsync(userId, menuId);
                return Ok(ApiResponse<Dictionary<string, object>>.SuccessResult(preferences));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting preferences for menuId: {MenuId}", menuId);
                return StatusCode(500, ApiResponse.ErrorResult("Failed to get preferences"));
            }
        }


    }
}
