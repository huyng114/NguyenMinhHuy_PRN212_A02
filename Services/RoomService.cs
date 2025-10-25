using BusinessObjects.Entities;
using Repositories;

namespace Services
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository repo;
        public RoomService(IRoomRepository repo) => this.repo = repo;

        public Task AddAsync(RoomInformation room) => repo.AddAsync(room);
        public Task<List<RoomInformation>> GetAllAsync() => repo.GetAllAsync();
        public Task<List<RoomType>> GetTypesAsync() => repo.GetTypesAsync();
        public Task<bool> SafeDeleteAsync(int roomId) => repo.SafeDeleteAsync(roomId);
        public Task UpdateAsync(RoomInformation room) => repo.UpdateAsync(room);
    }
}
