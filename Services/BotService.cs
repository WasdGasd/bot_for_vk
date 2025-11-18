using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using VKBot.Web.Models;
using VKBot.Web.Services;
using System.Text.Json;

namespace VKBot.Web.Services
{
    // HostedService that periodically pings VK API to validate token and can be extended.
    public class BotService : BackgroundService
    {
        private readonly ILogger<BotService> _log;
        private readonly VkSettings _vk;
        private readonly ErrorLogger _errorLogger;
        private readonly LogService _logService;
        private readonly IHttpClientFactory _http;

        public BotService(ILogger<BotService> logger, IOptions<VkSettings> vkOptions, ErrorLogger errorLogger, LogService logService, IHttpClientFactory httpClientFactory)
        {
            _log = logger;
            _vk = vkOptions.Value;
            _errorLogger = errorLogger;
            _logService = logService;
            _http = httpClientFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _log.LogInformation("BotService starting.");
            await _errorLogger.LogAsync("Info", "BotService started.");

            // Validate token once on startup
            await ValidateTokenAsync();

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // Placeholder: future periodic tasks with VK API
                    await Task.Delay(TimeSpan.FromSeconds(60), stoppingToken);
                }
                catch (TaskCanceledException) { break; }
                catch (Exception ex)
                {
                    _log.LogError(ex, "Error in BotService loop");
                    await _errorLogger.LogAsync("Error", ex.Message);
                }
            }

            _log.LogInformation("BotService stopping.");
            await _errorLogger.LogAsync("Info", "BotService stopped.");
        }

        private async Task ValidateTokenAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_vk.ApiToken))
                {
                    await _errorLogger.LogAsync("Warn", "No VK token configured");
                    return;
                }
                var client = _http.CreateClient();
                var v = "5.131";
                var url = $"https://api.vk.com/method/groups.getById?group_id={_vk.GroupId}&access_token={_vk.ApiToken}&v={v}";
                var res = await client.GetAsync(url);
                var text = await res.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(text);
                if (doc.RootElement.TryGetProperty("response", out var resp))
                {
                    await _errorLogger.LogAsync("Info", $"VK token validated for group {_vk.GroupId}");
                }
                else if (doc.RootElement.TryGetProperty("error", out var err))
                {
                    var msg = err.GetProperty("error_msg").GetString() ?? "VK error";
                    await _errorLogger.LogAsync("Error", $"VK validation failed: {msg}");
                    _log.LogWarning("VK validation failed: {msg}", msg);
                }
                else
                {
                    await _errorLogger.LogAsync("Warn", "Unexpected VK response during validation");
                }
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync("Error", "Exception during VK validation: " + ex.Message);
            }
        }
    }
}
