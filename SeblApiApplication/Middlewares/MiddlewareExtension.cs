namespace cPointWebService.Middlewares
{
    public static class MiddlewareExtension
    {        
        public static void ConfigureExceptionMiddleware(this IApplicationBuilder app)
        {
            app.UseMiddleware<ExceptionHandler>();
        }

        public static IApplicationBuilder UseAntiXssMiddleware(this IApplicationBuilder app)
        {
            return app.UseMiddleware<AntiXssMiddleware>();
        }
    }
}
