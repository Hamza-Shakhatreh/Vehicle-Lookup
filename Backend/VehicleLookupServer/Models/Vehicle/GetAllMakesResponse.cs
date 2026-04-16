namespace VehicleLookupServer.Models.Vehicle
{
    public class GetAllMakesResponse
    {
        public int Count { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? SearchCriteria { get; set; }
        public List<MakeDto> Results { get; set; } = new();
    }
}
