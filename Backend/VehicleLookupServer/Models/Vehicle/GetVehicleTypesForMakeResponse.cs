namespace VehicleLookupServer.Models.Vehicle
{
    public class GetVehicleTypesForMakeResponse
    {
        public int Count { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? SearchCriteria { get; set; }
        public List<VehicleTypeDto> Results { get; set; } = new();
    }
}
