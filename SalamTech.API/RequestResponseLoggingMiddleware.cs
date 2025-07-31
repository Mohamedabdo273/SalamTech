using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.IO;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.Repositroy.Base;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.API
{
    //public class RequestResponseLoggingMiddleware
    //{
    //    private readonly RequestDelegate _next;
    //    private readonly ILogger _logger;
    //    public RequestResponseLoggingMiddleware(RequestDelegate next,
    //                                            ILoggerFactory loggerFactory)
    //    {
    //        _next = next;
    //        _logger = loggerFactory
    //                  .CreateLogger<RequestResponseLoggingMiddleware>();
    //    }
    //    public async Task Invoke(HttpContext context)
    //    {
    //        //code dealing with the request
    //        await _next(context);
    //        //code dealing with the response
    //    }
    //}
    public static class RequestResponseLoggingMiddlewareExtensions
    {
        

        public static IApplicationBuilder UseRequestResponseLogging(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequestResponseLoggingMiddleware>();
        }
    }
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger _logger;
      //  private IRepository<Log_Api> _Log_ApiRepository;
       // private readonly IUnitOfWork _unitOfWork;
        private readonly RecyclableMemoryStreamManager _recyclableMemoryStreamManager;
      private readonly IServiceScopeFactory _serviceScopeFactory;
      //  public MyScheduler() => _serviceScopeFactory = serviceScopeFactory;

        public RequestResponseLoggingMiddleware(RequestDelegate next, IServiceScopeFactory serviceScopeFactory,//IRepository<Log_Api> Log_ApiRepository,
                                                ILoggerFactory loggerFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;

            _next = next;
            _logger = loggerFactory
                      .CreateLogger<RequestResponseLoggingMiddleware>();
            _recyclableMemoryStreamManager = new RecyclableMemoryStreamManager();
             
        }
       // private async Task LogRequest(HttpContext context) { }
        //private async Task LogResponse(HttpContext context) { }
        public async Task Invoke(HttpContext context )
        {
            await LogRequest(context );
            await LogResponse(context );
        }
        private async Task insert(string schema,string host,string path,string QS,
            string body,bool Isrequest,string UserID,string token)
        {
            var log=new Log_Api();
            log.IsRequest = Isrequest;
            log.UserID = UserID;
            log._Host=host;
            log._Path=path;
            log._QueryString = QS;
            log._Body=body;
            log.UserToken= token;

            using (var scope = _serviceScopeFactory.CreateScope())
            {
                var repo = scope.ServiceProvider.GetRequiredService<IRepository<Log_Api>>();
                var unit = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                repo.Add(log);
                unit.Commit();
            }
            
             
        }
        private async Task LogResponse(HttpContext context )
        {
            var handler = new JwtSecurityTokenHandler();
            string authHeader = context.Request.Headers["Authorization"];
            string userID = "";
            if (authHeader != null)
            {
                authHeader = authHeader.Replace("Bearer ", "");
                var jsonToken = handler.ReadToken(authHeader);
                var tokenS = handler.ReadToken(authHeader) as JwtSecurityToken;

                userID = tokenS.Claims.First(claim => claim.Type == "nameid").Value;

            }
                var originalBodyStream = context.Response.Body;
                await using var responseBody = _recyclableMemoryStreamManager.GetStream();
                context.Response.Body = responseBody;
                await _next(context);
                context.Response.Body.Seek(0, SeekOrigin.Begin);
                var text = await new StreamReader(context.Response.Body).ReadToEndAsync();
                context.Response.Body.Seek(0, SeekOrigin.Begin);
                _logger.LogInformation($"Http Response Information:{Environment.NewLine}" +
                                       $"Schema:{context.Request.Scheme} " +
                                       $"Host: {context.Request.Host} " +
                                       $"Path: {context.Request.Path} " +
                                       $"QueryString: {context.Request.QueryString} " +
                                       $"Response Body: {text}");
                await insert(context.Request.Scheme, context.Request.Host.Value, context.Request.Path,
                      context.Request.QueryString.Value, text, true, userID, authHeader);
                await responseBody.CopyToAsync(originalBodyStream);
            }
        
        private async Task LogRequest(HttpContext context )
        {
            var handler = new JwtSecurityTokenHandler();
            string authHeader =context. Request.Headers["Authorization"];
            string userID = "";
            if (authHeader != null)
            {
                authHeader = authHeader.Replace("Bearer ", "");
                var jsonToken = handler.ReadToken(authHeader);
                var tokenS = handler.ReadToken(authHeader) as JwtSecurityToken;

               userID= tokenS.Claims.First(claim => claim.Type == "nameid").Value;

               
            }
           
            context.Request.EnableBuffering();
            await using var requestStream = _recyclableMemoryStreamManager.GetStream();
            await context.Request.Body.CopyToAsync(requestStream);
            var str = ReadStreamInChunks(requestStream);
            _logger.LogInformation($"Http Request Information:{Environment.NewLine}" +
                                   $"Schema:{context.Request.Scheme} " +
                                   $"Host: {context.Request.Host} " +
                                   $"Path: {context.Request.Path} " +
                                   $"QueryString: {context.Request.QueryString} " +
                                   $"Request Body: {str}");
            await insert(context.Request.Scheme, context.Request.Host.Value, context.Request.Path,
                     context.Request.QueryString.Value, str, false, userID, authHeader);
            context.Request.Body.Position = 0;
        }
        private static string ReadStreamInChunks(Stream stream)
        {
            const int readChunkBufferLength = 4096;
            stream.Seek(0, SeekOrigin.Begin);
            using var textWriter = new StringWriter();
            using var reader = new StreamReader(stream);
            var readChunk = new char[readChunkBufferLength];
            int readChunkLength;
            do
            {
                readChunkLength = reader.ReadBlock(readChunk,
                                                   0,
                                                   readChunkBufferLength);
                textWriter.Write(readChunk, 0, readChunkLength);
            } while (readChunkLength > 0);
            return textWriter.ToString();
        }
        
    }
}
