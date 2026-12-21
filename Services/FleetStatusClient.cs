using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace CITADEL_NEXUS_PUBLIC.Services;

/// <summary>
/// Read-only client that queries public Hugging Face Space health endpoints.
/// Contains no credentials, tokens, or private/loopback URLs.
/// </summary>
public sealed class FleetStatusClient(HttpClient httpClient)
{
    public const string TiaFleetHealthUrl = "https://dj-goanna-coding-tia.hf.space/v1/fleet/health";
    public const string OppoTiaHealthUrl = "https://dj-goanna-coding-oppo-tia.hf.space/v1/system/health";

    private readonly HttpClient _httpClient = httpClient;

    public async Task<FleetSnapshot> FetchAsync(CancellationToken ct = default)
    {
        var fleetTask = FetchTiaFleetAsync(ct);
        var ragTask = FetchOppoTiaAsync(ct);
        await Task.WhenAll(fleetTask, ragTask);

        return new FleetSnapshot
        {
            CheckedAtUtc = DateTimeOffset.UtcNow,
            Fleet = fleetTask.Result,
            Rag = ragTask.Result
        };
    }

    private async Task<TiaFleetResult> FetchTiaFleetAsync(CancellationToken ct)
    {
        try
        {
            var payload = await _httpClient.GetFromJsonAsync<TiaFleetResponse>(TiaFleetHealthUrl, ct);
            if (payload?.Nodes is null)
            {
                return new TiaFleetResult { Error = "TIA returned an empty fleet payload." };
            }

            return new TiaFleetResult
            {
                Reachable = true,
                Timestamp = payload.Timestamp,
                Nodes = payload.Nodes
            };
        }
        catch (Exception ex)
        {
            return new TiaFleetResult { Error = $"Unable to reach TIA switchboard: {ex.Message}" };
        }
    }

    private async Task<OppoTiaResult> FetchOppoTiaAsync(CancellationToken ct)
    {
        try
        {
            var payload = await _httpClient.GetFromJsonAsync<OppoTiaHealthResponse>(OppoTiaHealthUrl, ct);
            if (payload is null)
            {
                return new OppoTiaResult { Error = "Oppo-TIA returned an empty health payload." };
            }

            return new OppoTiaResult
            {
                Reachable = true,
                Status = payload.Status ?? "unknown",
                Version = payload.Version ?? "-",
                ChunksIndexed = payload.Rag?.ChunksIndexed ?? 0,
                Backend = payload.Rag?.Backend ?? "-",
                EmbedModel = payload.Rag?.VectorStore?.EmbedModel ?? "-",
                Personas = payload.Personas?.Names ?? []
            };
        }
        catch (Exception ex)
        {
            return new OppoTiaResult { Error = $"Unable to reach Oppo-TIA RAG API: {ex.Message}" };
        }
    }

    public sealed class FleetSnapshot
    {
        public DateTimeOffset CheckedAtUtc { get; set; }
        public TiaFleetResult Fleet { get; set; } = new();
        public OppoTiaResult Rag { get; set; } = new();
    }

    public sealed class TiaFleetResult
    {
        public bool Reachable { get; set; }
        public string? Timestamp { get; set; }
        public string? Error { get; set; }
        public List<FleetNodeStatus> Nodes { get; set; } = [];
    }

    public sealed class OppoTiaResult
    {
        public bool Reachable { get; set; }
        public string Status { get; set; } = "offline";
        public string Version { get; set; } = "-";
        public int ChunksIndexed { get; set; }
        public string Backend { get; set; } = "-";
        public string EmbedModel { get; set; } = "-";
        public List<string> Personas { get; set; } = [];
        public string? Error { get; set; }
    }

    public sealed class FleetNodeStatus
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("role")]
        public string Role { get; set; } = "";

        [JsonPropertyName("reachable")]
        public bool Reachable { get; set; }

        [JsonPropertyName("http_status")]
        public int? HttpStatus { get; set; }
    }

    private sealed class TiaFleetResponse
    {
        [JsonPropertyName("nodes")]
        public List<FleetNodeStatus>? Nodes { get; set; }

        [JsonPropertyName("timestamp")]
        public string? Timestamp { get; set; }
    }

    private sealed class OppoTiaHealthResponse
    {
        [JsonPropertyName("status")]
        public string? Status { get; set; }

        [JsonPropertyName("version")]
        public string? Version { get; set; }

        [JsonPropertyName("rag")]
        public RagInfo? Rag { get; set; }

        [JsonPropertyName("personas")]
        public PersonaInfo? Personas { get; set; }
    }

    private sealed class RagInfo
    {
        [JsonPropertyName("chunks_indexed")]
        public int ChunksIndexed { get; set; }

        [JsonPropertyName("backend")]
        public string? Backend { get; set; }

        [JsonPropertyName("vector_store")]
        public VectorStoreInfo? VectorStore { get; set; }
    }

    private sealed class VectorStoreInfo
    {
        [JsonPropertyName("embed_model")]
        public string? EmbedModel { get; set; }
    }

    private sealed class PersonaInfo
    {
        [JsonPropertyName("names")]
        public List<string>? Names { get; set; }
    }
}
