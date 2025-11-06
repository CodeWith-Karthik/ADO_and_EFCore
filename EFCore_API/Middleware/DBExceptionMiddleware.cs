using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EFCore_API.Middleware
{
    //https://learn.microsoft.com/en-us/sql/relational-databases/errors-events/database-engine-events-and-errors-2000-to-2999?view=sql-server-ver16
    public class DBExceptionMiddleware
    {
        private readonly RequestDelegate _requestDelegate;
        private readonly ILogger<DBExceptionMiddleware> _logger;

        public DBExceptionMiddleware(RequestDelegate requestDelegate, ILogger<DBExceptionMiddleware> logger)
        {
            _requestDelegate = requestDelegate;
            _logger = logger;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            try
            {
                await _requestDelegate(httpContext);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception has occurred.");
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            string userMessage = "An unexpected error occurred.";
            string details = exception.Message;

            if (exception is DbUpdateException dbEx && dbEx.InnerException is SqlException sqlEx)
            {
                switch (sqlEx.Number)
                {
                    case 547: // CHECK or FK constraint
                        if (sqlEx.Message.Contains("CK_Student_Age"))
                        {
                            userMessage = "Age must be between 18 and 30.";
                        }
                        else if (sqlEx.Message.Contains("FOREIGN KEY"))
                        {
                            var fkMatch = System.Text.RegularExpressions.Regex.Match(
                                sqlEx.Message,
                                @"table ""dbo\.([^""]+)"""
                            );

                            if (fkMatch.Success)
                            {
                                var table = fkMatch.Groups[1].Value;
                                userMessage = $"Invalid reference. Related {table} does not exist.";
                            }
                            else
                            {
                                userMessage = "Invalid foreign key reference.";
                            }
                        }
                        else if (sqlEx.Message.Contains("CK_Staff_OfficialEmailAddress"))
                        {
                            userMessage = "Please enter valid official email address";
                        }
                        else if (sqlEx.Message.Contains("CK_StaffDetails_PersonalEmailAddress"))
                        {
                            userMessage = "Please enter valid personal email address";
                        }
                        else
                        {
                            userMessage = "Constraint violation on one of the fields.";
                        }
                        break;

                    case 2628: // String or binary data truncated
                        var lenMatch = System.Text.RegularExpressions.Regex.Match(
                            sqlEx.Message,
                            @"column '([^']+)'"
                        );

                        if (lenMatch.Success)
                        {
                            var column = lenMatch.Groups[1].Value;
                            userMessage = column switch
                            {
                                "PhoneNumber" => "Phone number is too long (max 10 digits).",
                                _ => $"{column} value is too long."
                            };
                        }
                        else
                        {
                            userMessage = "One of the values is too long.";
                        }
                        break;

                    case 2627: // Unique constraint violation
                    case 2601: // Unique index violation
                        userMessage = "Duplicate value not allowed.";
                        break;
                }

                context.Response.StatusCode = StatusCodes.Status400BadRequest;
            }
            else
            {
                switch (exception)
                {
                    case InvalidOperationException invalidOpEx
                        when invalidOpEx.Message.Contains("has been severed"):
                        var relMatch = System.Text.RegularExpressions.Regex.Match(
                            invalidOpEx.Message,
                            @"entity types '([^']+)' and '([^']+)'"
                        );

                        if (relMatch.Success)
                        {
                            var parent = relMatch.Groups[1].Value;
                            var child = relMatch.Groups[2].Value;
                            userMessage = $"Delete restricted. {parent} cannot be deleted because related {child} exists.";
                        }
                        else
                        {
                            userMessage = "Delete restricted due to required relationship.";
                        }

                        context.Response.StatusCode = StatusCodes.Status400BadRequest;
                        break;

                    default:
                        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                        break;
                }
            }

            await context.Response.WriteAsJsonAsync(new ErrorResponse
            {
                Message = userMessage,
                ErrorDetails = details
            });
        }


        public class ErrorResponse
        {
            public string Message { get; set; } = string.Empty;
            public string ErrorDetails { get; set; } = string.Empty;
        }
    }

}
