using System.Collections.Generic;
using LEI_SEM5_PI_2025_26_3DL_E_04.Models;

namespace LEI_SEM5_PI_2025_26_3DL_E_04.Repositories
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
