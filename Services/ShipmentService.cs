using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using HubLink.Models;
using Microsoft.Extensions.Configuration;

namespace HubLink.Services;

public record FetchResult(bool IsSuccess, List<Shipment> Shipments, string Message);

public interface IShipmentService
{
    string ConfiguredBranch { get; }
    Task<FetchResult> GetShipmentsAsync(CancellationToken ct = default);
}

public class ShipmentService : IShipmentService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    private readonly string _endpointPath;
    private readonly string _testMode;
    public string ConfiguredBranch { get; }

    public ShipmentService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _baseUrl = config["HubLinkApi:BaseUrl"]?.TrimEnd('/') ?? "http://127.0.0.1:5081";
        _endpointPath = config["HubLinkApi:EndpointPath"] ?? "/api/shipments";
        ConfiguredBranch = config["HubLinkApi:BranchCode"] ?? "BR-001";
        _testMode = config["HubLinkApi:TestMode"] ?? string.Empty;

        int timeoutSec = int.TryParse(config["HubLinkApi:TimeoutSeconds"], out var t) ? t : 5;
        _httpClient.Timeout = TimeSpan.FromSeconds(timeoutSec);
    }

    public async Task<FetchResult> GetShipmentsAsync(CancellationToken ct = default)
    {
        var url = $"{_baseUrl}{_endpointPath}?branchCode={Uri.EscapeDataString(ConfiguredBranch)}";
        if (!string.IsNullOrWhiteSpace(_testMode))
        {
            url += $"&mode={Uri.EscapeDataString(_testMode)}";
        }

        try
        {
            using var response = await _httpClient.GetAsync(url, ct);

            if (!response.IsSuccessStatusCode)
            {
                return new FetchResult(
                    false,
                    new List<Shipment>(),
                    $"Server returned HTTP {(int)response.StatusCode} ({response.ReasonPhrase})."
                );
            }

            var json = await response.Content.ReadAsStringAsync(ct);
            var parsed = JsonSerializer.Deserialize<ShipmentResponse>(json);

            if (parsed == null || parsed.Shipments == null || string.IsNullOrWhiteSpace(parsed.BranchCode))
            {
                return new FetchResult(
                    false,
                    new List<Shipment>(),
                    "Received an invalid or incomplete response structure from the service."
                );
            }

            return new FetchResult(
                true,
                parsed.Shipments,
                parsed.Shipments.Count == 0
                    ? $"No shipments found for branch {ConfiguredBranch}."
                    : $"Loaded {parsed.Shipments.Count} shipment(s) for {ConfiguredBranch}."
            );
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            return new FetchResult(false, new List<Shipment>(), "Request timed out. The server took too long to respond.");
        }
        catch (HttpRequestException ex)
        {
            return new FetchResult(false, new List<Shipment>(), $"Unable to reach the shipment service: {ex.Message}");
        }
        catch (JsonException)
        {
            return new FetchResult(false, new List<Shipment>(), "Failed to parse shipment data: malformed JSON received.");
        }
        catch (Exception ex)
        {
            return new FetchResult(false, new List<Shipment>(), $"Unexpected error: {ex.Message}");
        }
    }
}