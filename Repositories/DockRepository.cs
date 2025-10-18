using System.Collections.Generic;
using System.Linq;
using System;
using PortManagement.Data;
using PortManagement.Models;

namespace PortManagement.Repositories
{
    public class DockRepository : IDockRepository
    {
        private readonly AppDbContext _context;

        public DockRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Dock> GetAll()
        {
            return _context.Dock.ToList();
        }

        public Dock? GetById(int id)
        {
            return _context.Dock.Find(id);
        }

        public Dock Add(Dock dock)
        {
            _context.Docks.Add(dock);
            _context.SaveChanges();
            return dock;
        }

        public void Update(Dock dock)
        {
            _context.Docks.Update(dock);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var dock = _context.Docks.Find(id);
            if (dock != null)
            {
                _context.Docks.Remove(dock);
                _context.SaveChanges();
            }
        }
    }
}