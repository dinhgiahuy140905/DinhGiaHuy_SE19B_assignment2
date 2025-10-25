using DinhGiaHuyModels;

namespace DinhGiaHuyDAL
{
    public class RoomTypeRepository : Repository<RoomType>, IRoomTypeRepository
    {
        public RoomTypeRepository(HotelDbContext context) : base(context)
        {
        }
    }
}

