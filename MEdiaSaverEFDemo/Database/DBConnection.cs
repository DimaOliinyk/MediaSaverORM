using MEdiaSaverEFDemo.Database;
using Microsoft.EntityFrameworkCore;

namespace MediaSaverEFDemo.Database;

public class SingletonDBConnection<T> 
    : IDisposable 
    where T : DbContext, IDisposable, new()
{
    private static T? _instance = null;
    public static T Connection { get => _instance ?? new T(); }

    public void Dispose() => _instance?.Dispose();
}
