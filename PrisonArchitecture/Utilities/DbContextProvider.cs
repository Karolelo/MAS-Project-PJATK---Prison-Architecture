using Microsoft.EntityFrameworkCore;
using PrisonArchitecture.DbContext;

namespace PrisonArchitecture.Utilities;

public static class DbContextProvider
{
    private static Microsoft.EntityFrameworkCore.DbContext _context = new MyDbContext();

    public static Microsoft.EntityFrameworkCore.DbContext Context
    {
        get
        {
            if( _context == null)
                _context = new MyDbContext();
            return _context;
        }
    }
    
    public static void Dispose()
    {
        _context.Database.CloseConnection();
        _context?.Dispose();
        _context = null;
    }
}