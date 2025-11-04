using MEdiaSaverEFDemo.Database;
using MEdiaSaverEFDemo.Model;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace MEdiaSaverEFDemo;

internal class Program
{
    static async Task Main(string[] args)
    {
        using (var db = new MediaNpgsqlContext())
        {
            if (!db.Database.CanConnect())
                throw new InvalidOperationException("Unable to connect to database");

            var video = new Video
            {
                MediaPath = Path.Combine(Directory.GetCurrentDirectory(), "Video1.mov"),
                Description = "Some Video",
                Name = "Video 1",
                PathToThumbnail = Path.Combine(Directory.GetCurrentDirectory(), "Video1Thumbnail.jpg"),
                DateOfCreation = DateTime.UtcNow,
            };
            await db.Videos.AddAsync(video);
            var image = new Media
            {
                MediaPath = Path.Combine(Directory.GetCurrentDirectory(), "Image1.jpg"),
                Description = "Some image",
                Name = "Image 1",
                DateOfCreation = DateTime.UtcNow,
            };
            await db.Media.AddAsync(image);

            var tag1 = new MediaTag { Name = "Tag 1" };
            var tag2 = new MediaTag { Name = "Tag 2" };
            var tag3 = new MediaTag { Name = "Tag 3" };
            await db.Tags.AddRangeAsync(tag1, tag2, tag3);

            video.Tags.AddRange(new List<MediaTag>() { tag1, tag2 });
            image.Tags.AddRange(new List<MediaTag>() { tag2, tag3 });

            await db.SaveChangesAsync();

            var mediaItems = await db.Media
                                 .Include(x => x.Tags)
                                 .ToListAsync();
            
            foreach (var m in mediaItems)
            {
                if(m is Video)
                    Console.WriteLine($"Video {m.Name}");
                else
                    Console.WriteLine($"Media {m.Name}");

                m.Tags.ForEach(t => Console.WriteLine($"  {t.Name}"));
            }
            
            // Editing
            var mediaToBeEdited = await db.Media.FirstOrDefaultAsync();
            if (mediaToBeEdited is not null)
            { 
                mediaToBeEdited.Name = $"New Name";
                await db.SaveChangesAsync();
            }

            mediaItems = await db.Media
                                 .Include(x => x.Tags)
                                 .ToListAsync();
            foreach (var m in mediaItems)
            {
                if (m is Video)
                    Console.WriteLine($"Video {m.Name}");
                else
                    Console.WriteLine($"Media {m.Name}");

                m.Tags.ForEach(t => Console.WriteLine($"  {t.Name}"));
            }

            // Deleting
            var mediaToBeDeleting = await db.Media.FirstOrDefaultAsync();
            if (mediaToBeDeleting is not null)
            {
                db.Media.Remove(mediaToBeDeleting);
                await db.SaveChangesAsync();
            }

            mediaItems = await db.Media
                                 .Include(x => x.Tags)
                                 .ToListAsync();
            foreach (var m in mediaItems)
            {
                if (m is Video)
                    Console.WriteLine($"Video {m.Name}");
                else
                    Console.WriteLine($"Media {m.Name}");

                m.Tags.ForEach(t => Console.WriteLine($"  {t.Name}"));
            }
        }
    }
}
