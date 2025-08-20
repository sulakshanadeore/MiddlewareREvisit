using System.Net;
using System.Text.Json;

namespace MiddlewareREvisit
{
    public class ExceptionHandlingMiddleware
    {

        //(Delegate)Func lambda----(16 parameters,last 1 parameter return type)
        RequestDelegate _next;
        ILogger<ExceptionHandlingMiddleware> _logger;
            


        public ExceptionHandlingMiddleware(RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
          
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
           
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                var errorresponse = new
                {

                    StatusCodeFromServer = context.Response.StatusCode,
                    MessageFromServer = "Something went wrong",
                    DetailedMessageError = ex.Message
                };

                //Json serializer is used for sending the response in json format, as it is the default communication format for web api
                //JsonSerilizer is a class having Serialize(means Write) method()
                var json = JsonSerializer.Serialize(errorresponse);
                await context.Response.WriteAsync(json);

            }
        }
    }
}
