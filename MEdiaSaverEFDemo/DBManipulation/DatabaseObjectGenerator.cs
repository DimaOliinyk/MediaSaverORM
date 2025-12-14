using MEdiaSaverEFDemo.Database;
using MEdiaSaverEFDemo.Model;

namespace MediaSaverEFDemo.DBManipulation;

public static class DatabaseObjectGenerator
{
    public static void GenerateMediaInstances(MediaNpgsqlContext db, int entitiesCount, int threadCount = 5) 
    {
        var randomOffeset = new Random().Next();
        object locker = new();
        for (int i = 1; i < threadCount; i++)
        {
            var thread = new Thread(() =>
            {
                lock (locker)
                {
                    for (int j = 0; j < entitiesCount / threadCount; j++)
                    {
                        var m = new Media()
                        {
                            MediaId = Guid.NewGuid(),
                            DateOfCreation = DateTime.UtcNow,
                            Description = GenerateNewPath(),
                            MediaPath = GenerateNewPath(),
                            ViewsCount = 0,
                            Name = GenerateNewPath(),
                            Tags = new()
                        };

                        db.Media.Add(m);
                        db.SaveChanges();
                    }
                }
            });
            thread.Name = $"InstanceGenerationThread_{i}";
            thread.Start();
        }
    }

    private static int pathCount = new Random().Next();

    public static string GenerateNewPath() =>
        $"New Generated Path {pathCount++}";

}
