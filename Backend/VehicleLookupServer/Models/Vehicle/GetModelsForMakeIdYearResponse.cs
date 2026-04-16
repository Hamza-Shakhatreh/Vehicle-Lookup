namespace VehicleLookupServer.Models.Vehicle
{
    public class GetModelsForMakeIdYearResponse
    {
        public int Count { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? SearchCriteria { get; set; }
        public List<ModelDto> Results { get; set; } = new();
    }
}
