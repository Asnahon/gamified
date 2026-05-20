using Microsoft.AspNetCore.Components;

namespace gamified.Services
{
    public class ApiErrorHandler(NavigationManager navigationManager) : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            try
            {
                var response = await base.SendAsync(request, cancellationToken);
                return response;
            }
            catch (HttpRequestException)
            {
                // Graceful degradation: redirect to a generic error page
                navigationManager.NavigateTo("/api-error");
                // We return a dummy response to prevent complete crash
                return new HttpResponseMessage(System.Net.HttpStatusCode.ServiceUnavailable)
                {
                    Content = new StringContent("API is currently unavailable.")
                };
            }
        }
    }
}
