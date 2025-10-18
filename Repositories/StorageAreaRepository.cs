using System.Collections.Generic;
using System.Linq;
using System;
using LEI_SEM5_PI_2025_26_3DL_E_04.Data;
using LEI_SEM5_PI_2025_26_3DL_E_04.Models;

namespace LEI_SEM5_PI_2025_26_3DL_E_04.Repositories
{
    public class StorageAreaRepository : IStorageAreaRepository
    {
        private readonly AppDbContext _context;

        public StorageAreaRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<StorageArea> GetAll()
        {
            return _context.StorageAreas.ToList();
        }

        public StorageArea? GetById(int id)
        {
            return _context.StorageAreas.Find(id);
        }

        public StorageArea Add(StorageArea area)
        {
            _context.StorageAreas.Add(area);
            _context.SaveChanges();
            return area;
        }

        public void Update(StorageArea area)
        {
            if (area.Occupancy > area.MaxCapacity)
                throw new InvalidOperationException("Current occupancy cannot exceed maximum capacity.");

            _context.StorageAreas.Update(area);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var area = _context.StorageAreas.Find(id);
            if (area != null)
            {
                _context.StorageAreas.Remove(area);
                _context.SaveChanges();
            }
        }
    }
}
