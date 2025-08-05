using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Net.Http.Headers;

namespace LuanVanTotNghiep.Controllers
{
    [Route("/")]
    public class ChatProxyController : Controller
    {
        // Dependency injection for IHttpClientFactory to create HttpClient instances
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        // Constructor to initialize the IHttpClientFactory instance
        public ChatProxyController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        [Route("/query")]
        [HttpPost]
        public async Task<IActionResult> Proxy()
        {
            // The target proxy URI. This can be dynamically set or statically defined.
            Uri proxyUri = new(_configuration.GetSection("ChatServer").Value); // your config

            // Enforce the HTTP version for the request to HTTP/2
            Version proxyHttpVersion = new("2.0"); // your config

            // Get the incoming request from the client
            HttpRequest sourceRequest = this.Request;

            // Extract the query string from the source request, if any
            string? queryString = sourceRequest.QueryString.Value ?? null;

            // Build the target URI, appending the query string if it exists
            UriBuilder uriBuilder = new(proxyUri);
            if (queryString is not null)
            {
                uriBuilder.Query = queryString;
            }
            Uri targetUri = uriBuilder.Uri;

            // Create a new HTTP request message for the proxy target
            HttpRequestMessage proxyRequestMessage = new()
            {
                RequestUri = targetUri,
                Method = new HttpMethod(sourceRequest.Method), // Use the HTTP method from the source request
                Version = proxyHttpVersion
            };

            // Forward headers from the source request, except the "Cookie" header
            foreach (KeyValuePair<string, StringValues> header in sourceRequest.Headers)
            {
                if (!string.Equals(header.Key, "Cookie", StringComparison.OrdinalIgnoreCase))
                {
                    proxyRequestMessage.Headers.TryAddWithoutValidation(header.Key, header.Value.ToList());
                }
            }

            // Set the Host header to match the target URI's authority
            proxyRequestMessage.Headers.Host = targetUri.Authority;

            // Add the X-Forwarded-For header to indicate the client's IP address
            System.Net.IPAddress? requestIPAddress = sourceRequest.HttpContext.Connection.RemoteIpAddress;
            proxyRequestMessage.Headers.TryAddWithoutValidation("X-Forwarded-For", requestIPAddress?.ToString());

            // Forward the body of the source request to the proxy target
            proxyRequestMessage.Content = new StreamContent(sourceRequest.Body);
            if (sourceRequest.Headers.TryGetValue("Content-Type", out StringValues value))
            {
                string? contentType = value;
                if (contentType is not null)
                {
                    proxyRequestMessage.Content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                }
            }

            // Create an HttpClient instance using the factory and send the proxy request
            HttpClient httpClient = _httpClientFactory.CreateClient("OpenAPIProxy"); // replace this with your config
            HttpResponseMessage proxyResponse = await httpClient.SendAsync(proxyRequestMessage).ConfigureAwait(false);

            // Read the response content and its type from the proxy response
            string proxyResponseContent = await proxyResponse.Content.ReadAsStringAsync();
            string? proxyResponseContentType = proxyResponse.Content.Headers.ContentType?.ToString();

            // Return the response from the proxy target as the result of this action
            return new ContentResult
            {
                StatusCode = (int)proxyResponse.StatusCode, // Use the same status code as the proxy response
                Content = proxyResponseContent, // Forward the response content
                ContentType = proxyResponseContentType // Set the content type
            };
        }
    }
}
