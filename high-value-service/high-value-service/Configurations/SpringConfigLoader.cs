using high_value_service.DTOs;

namespace high_value_service.Configurations;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;

public static class SpringConfigLoader
{
    public static async Task LoadAsync(
        IConfigurationBuilder config,
        string appName,
        string profile,
        string configServerUrl)
    {
        using var http = new HttpClient();

        var url = $"{configServerUrl}/{appName}/{profile}";
        var response = await http.GetFromJsonAsync<SpringConfigResponse>(url);

        var data = new Dictionary<string, string?>();

        foreach (var source in response!.PropertySources)
        {
            foreach (var kv in source.Source)
            {
                data[kv.Key.Replace(".", ":")] = kv.Value?.ToString();
            }
        }

        config.AddInMemoryCollection(data);
    }
}
