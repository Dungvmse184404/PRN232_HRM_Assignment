using System.Text.Json;
using HRM.Assignment.Prediction.Domain.Forecasts;

namespace HRM.Assignment.Prediction.Application.Common.Ai;

/// <summary>
/// Parses the AI's JSON answer into raw per-horse probabilities. Defensive by design: models wrap
/// JSON in prose or code fences, so we extract the outermost object before parsing. Normalization
/// is NOT done here - that is the domain's job (<see cref="RaceForecast.Publish"/>). Pure/static so
/// it is unit-testable without any infrastructure.
/// </summary>
public static class ForecastResponseParser
{
    /// <summary>
    /// Extracts <c>{ "horses": [ { horseId, winProbability, reasoning } ] }</c> from the model text.
    /// Rows with an unparceable id or probability are skipped. Returns false if nothing usable was found.
    /// </summary>
    public static bool TryParse(string? content, out List<ForecastHorseResult> results)
    {
        results = new List<ForecastHorseResult>();
        if (string.IsNullOrWhiteSpace(content)) return false;

        var json = ExtractJsonObject(content);
        if (json is null) return false;

        JsonElement root;
        try
        {
            using var doc = JsonDocument.Parse(json);
            root = doc.RootElement.Clone();
        }
        catch (JsonException)
        {
            return false;
        }

        if (root.ValueKind != JsonValueKind.Object
            || !root.TryGetProperty("horses", out var horses)
            || horses.ValueKind != JsonValueKind.Array)
            return false;

        foreach (var h in horses.EnumerateArray())
        {
            if (h.ValueKind != JsonValueKind.Object) continue;
            if (!h.TryGetProperty("horseId", out var idEl)) continue;
            if (!Guid.TryParse(idEl.GetString(), out var horseId)) continue;

            var prob = ReadDecimal(h, "winProbability");
            if (prob is null) continue;

            string? reasoning = h.TryGetProperty("reasoning", out var rEl) && rEl.ValueKind == JsonValueKind.String
                ? rEl.GetString()
                : null;
            if (reasoning is { Length: > 1000 }) reasoning = reasoning[..1000];

            results.Add(new ForecastHorseResult(horseId, prob.Value, reasoning));
        }

        return results.Count > 0;
    }

    private static decimal? ReadDecimal(JsonElement obj, string name)
    {
        if (!obj.TryGetProperty(name, out var el)) return null;
        return el.ValueKind switch
        {
            JsonValueKind.Number when el.TryGetDecimal(out var d) => d,
            JsonValueKind.String when decimal.TryParse(el.GetString(), out var d) => d,
            _ => null
        };
    }

    /// <summary>Returns the substring from the first '{' to its matching '}', or null.</summary>
    private static string? ExtractJsonObject(string text)
    {
        var start = text.IndexOf('{');
        if (start < 0) return null;

        var depth = 0;
        var inString = false;
        var escaped = false;
        for (var i = start; i < text.Length; i++)
        {
            var c = text[i];
            if (inString)
            {
                if (escaped) escaped = false;
                else if (c == '\\') escaped = true;
                else if (c == '"') inString = false;
                continue;
            }

            switch (c)
            {
                case '"': inString = true; break;
                case '{': depth++; break;
                case '}':
                    depth--;
                    if (depth == 0) return text.Substring(start, i - start + 1);
                    break;
            }
        }

        return null;
    }
}
