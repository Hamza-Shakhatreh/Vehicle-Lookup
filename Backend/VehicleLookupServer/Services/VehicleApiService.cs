using Microsoft.Extensions.Options;
using System.Text.Json;
using VehicleLookupServer.Interfaces;
using VehicleLookupServer.Models.Settings;
using VehicleLookupServer.Models.Vehicle;

namespace VehicleLookupServer.Services
{
    public class VehicleApiService : IVehicleApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<VehicleApiService> _logger;
        private readonly VehicleApiSettings _vehicleApiSettings;

        public VehicleApiService(
            HttpClient httpClient,
            ILogger<VehicleApiService> logger,
            IOptions<VehicleApiSettings> vehicleApiSettings)
        {
            _httpClient = httpClient;
            _logger = logger;
            _vehicleApiSettings = vehicleApiSettings.Value;
        }


        public async Task<GetAllMakesResponse?> GetAllMakesAsync()
        {
            const string methodName = nameof(GetAllMakesAsync);

            try
            {
                _logger.LogInformation("Start {MethodName}", methodName);

                var endpoint = "getallmakes?format=json";
                var result = await SendGetAsync<GetAllMakesResponse>(endpoint);

                _logger.LogInformation("End {MethodName}", methodName);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in {MethodName}", methodName);
                throw;
            }
        }

        public async Task<GetVehicleTypesForMakeResponse?> GetVehicleTypesForMakeIdAsync(int makeId)
        {
            const string methodName = nameof(GetVehicleTypesForMakeIdAsync);

            try
            {
                _logger.LogInformation("Start {MethodName} with MakeId: {MakeId}", methodName, makeId);

                var endpoint = $"GetVehicleTypesForMakeId/{makeId}?format=json";
                var result = await SendGetAsync<GetVehicleTypesForMakeResponse>(endpoint);

                _logger.LogInformation("End {MethodName} with MakeId: {MakeId}", methodName, makeId);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in {MethodName} with MakeId: {MakeId}", methodName, makeId);
                throw;
            }
        }

        public async Task<GetModelsForMakeIdYearResponse?> GetModelsForMakeIdYearAsync(int makeId, int modelYear)
        {
            const string methodName = nameof(GetModelsForMakeIdYearAsync);

            try
            {
                _logger.LogInformation("Start {MethodName} with MakeId: {MakeId}, ModelYear: {ModelYear}", methodName,makeId,modelYear);

                var endpoint = $"GetModelsForMakeIdYear/makeId/{makeId}/modelyear/{modelYear}?format=json";
                var result = await SendGetAsync<GetModelsForMakeIdYearResponse>(endpoint);

                _logger.LogInformation("End {MethodName} with MakeId: {MakeId}, ModelYear: {ModelYear}", methodName,makeId,modelYear);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in {MethodName} with MakeId: {MakeId}, ModelYear: {ModelYear}", methodName, makeId, modelYear);

                throw;
            }
        }

        private async Task<T?> SendGetAsync<T>(string endpoint)
        {
            const string methodName = nameof(SendGetAsync);

            try
            {
                var fullUrl = $"{_vehicleApiSettings.BaseUrl}{endpoint}";
                _logger.LogInformation("Start {MethodName}. Sending GET request to {FullUrl}", methodName, fullUrl);

                using var response = await _httpClient.GetAsync(endpoint);
                var content = await response.Content.ReadAsStringAsync();

                _logger.LogInformation("Response received in {MethodName}. StatusCode: {StatusCode} for {FullUrl}", methodName,(int)response.StatusCode,fullUrl);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning( "External API returned non-success status code in {MethodName}. Url: {FullUrl}, StatusCode: {StatusCode}, Response: {Response}", methodName, fullUrl,  (int)response.StatusCode, content);
                    throw new HttpRequestException("External API call failed. Endpoint: {endpoint}, StatusCode: {(int)response.StatusCode}, Response: {content}");
                }

                if (string.IsNullOrWhiteSpace(content))
                {
                    _logger.LogWarning("Empty response body returned from {FullUrl}", fullUrl);
                    return default;
                }

                var result = JsonSerializer.Deserialize<T>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (result == null)
                {
                    _logger.LogWarning("Deserialization returned null for {FullUrl}", fullUrl);
                    return default;
                }

                _logger.LogInformation("End {MethodName}. Request completed successfully for {FullUrl}", methodName, fullUrl);

                return result;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP error in {MethodName} for endpoint: {Endpoint}", methodName, endpoint);
                throw;
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "JSON deserialization error in {MethodName} for endpoint: {Endpoint}", methodName, endpoint);
                throw new ApplicationException("Failed to deserialize the external API response.", ex);
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex, "Request timeout in {MethodName} for endpoint: {Endpoint}", methodName, endpoint);
                throw new TimeoutException("The external API request timed out.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in {MethodName} for endpoint: {Endpoint}", methodName, endpoint);
                throw new ApplicationException("An unexpected error occurred while calling the external API.", ex);
            }
        }
    }
}
