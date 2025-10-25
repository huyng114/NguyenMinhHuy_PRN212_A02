using BusinessObjects.Entities;


namespace Services
{
    public interface IRoomService
    {
        Task<List<RoomInformation>> GetAllAsync();
        Task<List<RoomType>> GetTypesAsync();
        Task AddAsync(RoomInformation room);
        Task UpdateAsync(RoomInformation room);
        Task<bool> SafeDeleteAsync(int roomId);
    }
}
