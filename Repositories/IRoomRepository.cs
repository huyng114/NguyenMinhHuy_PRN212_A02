using BusinessObjects.Entities;


namespace Repositories
{
    public interface IRoomRepository
    {
        Task<List<RoomInformation>> GetAllAsync();
        Task<List<RoomType>> GetTypesAsync();
        Task AddAsync(RoomInformation r);
        Task UpdateAsync(RoomInformation r);
        Task<bool> SafeDeleteAsync(int roomId);
    }
}
