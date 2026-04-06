using Handsondotnet.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Handsondotnet.Services
{
    public class SchemaService(IConfiguration configuration)
    {
        private readonly HttpClient _httpClient = new();
        private readonly IConfiguration _configuration = configuration;

        public async Task<List<Schema>> GetGradeSchema()
        {
            try
            {
                var schemaUrl = _configuration["Api:SchemaUrl"] ?? throw new InvalidOperationException("Api:SchemaUrl not configured");
                var response = await _httpClient.GetAsync(schemaUrl);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var schemas = JsonSerializer.Deserialize<List<Schema>>(json, options);

                return schemas ?? [];
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching schema from API: {ex.Message}");
                return [];
            }
        }
    }
}
    