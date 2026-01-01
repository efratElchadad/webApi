using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Globalization;
using System.Threading.Tasks;
using System.Globalization;
using FileServices;
using FileServices.Interface;
using Microsoft.AspNetCore.Http.Timeouts;
using myModels;
using System.Globalization;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using System.Data;
using Microsoft.AspNetCore.Builder;

namespace middleware.Middlewares
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class RequestCultureMiddleware
    {
        private readonly RequestDelegate _next;

      static string path = @"H:\API\MyProject\middleWare.txt";

       private IFileService<string> _file = new ReadWrite<string>();

        public RequestCultureMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public Task Invoke(HttpContext httpContext)
        {
            // var cultureQuery = httpContext.Request.Query["culture"];
            // if (!string.IsNullOrWhiteSpace(cultureQuery))
            // {
            //     var culture = new CultureInfo(cultureQuery);
            //     CultureInfo.CurrentCulture = culture;
            //     CultureInfo.CurrentUICulture = culture;
            // }
        _file.Write("the time: "+DateTime.Now, path);
        _file.Write("the header: "+httpContext.Request.Headers.ToString(), path);
        _file.Write("the body: "+httpContext.Request.Body.ToString(),path);
        _file.Write("the method:"+httpContext.Request.Method.ToString(),path);
          
        var task=_next(httpContext);
        _file.Write("the time: "+DateTime.Now.ToString(), path);
        _file.Write("the statuscode: "+httpContext.Response.StatusCode.ToString(), path);
            return _next(httpContext);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class RequestCultureMiddlewareExtensions
    {
        public static IApplicationBuilder Userc(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequestCultureMiddleware>();
        }
    }
}