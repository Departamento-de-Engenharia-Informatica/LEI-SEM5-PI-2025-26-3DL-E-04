using System.Collections.Generic;
using PortManagement.Models;

namespace PortManagement.Repositories
{
    public interface IStorageAreaRepository
    {
        IEnumerable<StorageArea> GetAll();
        StorageArea? GetById(int id);
        StorageArea Add(StorageArea area);
        void Update(StorageArea area);
        void Delete(int id);
    }
}
