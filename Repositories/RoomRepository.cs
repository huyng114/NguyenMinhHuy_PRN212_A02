using BusinessObjects.Entities;
using DataAccess.DAO;


namespace Repositories
{
    public class RoomRepository : IRoomRepository
    {
        public Task AddAsync(RoomInformation r) => RoomDAO.Instance.AddAsync(r);
        public Task<List<RoomInformation>> GetAllAsync() => RoomDAO.Instance.GetAllAsync();
        public Task<List<RoomType>> GetTypesAsync() => RoomDAO.Instance.GetTypesAsync();
        public Task<bool> SafeDeleteAsync(int roomId) => RoomDAO.Instance.SafeDeleteAsync(roomId);
        public Task UpdateAsync(RoomInformation r) => RoomDAO.Instance.UpdateAsync(r);
    }
}
