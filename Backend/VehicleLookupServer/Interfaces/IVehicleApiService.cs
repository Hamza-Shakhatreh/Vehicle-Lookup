using VehicleLookupServer.Models.Vehicle;

namespace VehicleLookupServer.Interfaces
{
    public interface IVehicleApiService
    {
        Task<GetAllMakesResponse?> GetAllMakesAsync();
        Task<GetVehicleTypesForMakeResponse?> GetVehicleTypesForMakeIdAsync(int makeId);
        Task<GetModelsForMakeIdYearResponse?> GetModelsForMakeIdYearAsync(int makeId, int modelYear);
    }
}
