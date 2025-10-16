using PortManagement.Models

namespace PortManagement.Repositories
{
    public class DockRepository : BaseRepository<Dock, DockID>, IDockRepository
    {
    
        public DockRepository(PortManagementContext context):base(context.Docks)
        {
           
        }


    }
}