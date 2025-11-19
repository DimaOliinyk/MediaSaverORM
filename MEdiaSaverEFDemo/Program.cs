using MEdiaSaverEFDemo.Database;
using MEdiaSaverEFDemo.Model;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Diagnostics;

namespace MEdiaSaverEFDemo;

internal class Program
{
    static async Task Main(string[] args)
    {
        /* ===== Example Lab1 ======
        
        using (var db = new MediaNpgsqlContext())
        {
            if (!db.Database.CanConnect())
                throw new InvalidOperationException("Unable to connect to database");

            var video = new Video
            {
                MediaPath = Path.Combine(Directory.GetCurrentDirectory(), "Video2.mov"),
                Description = "Some Video",
                Name = "Video 2",
                PathToThumbnail = Path.Combine(Directory.GetCurrentDirectory(), "Video2Thumbnail.jpg"),
                DateOfCreation = DateTime.UtcNow,
            };
            await db.Videos.AddAsync(video);
            var image = new Media
            {
                MediaPath = Path.Combine(Directory.GetCurrentDirectory(), "Image2.jpg"),
                Description = "Some image",
                Name = "Image 2",
                DateOfCreation = DateTime.UtcNow,
            };
            await db.Media.AddAsync(image);

            var tag1 = new MediaTag { Name = "Tag 4" };
            var tag2 = new MediaTag { Name = "Tag 5" };
            var tag3 = new MediaTag { Name = "Tag 6" };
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
            //var mediaToBeDeleting = await db.Media.FirstOrDefaultAsync();
            //if (mediaToBeDeleting is not null)
            //{
            //    db.Media.Remove(mediaToBeDeleting);
            //    await db.SaveChangesAsync();
            //}

            //mediaItems = await db.Media
            //                     .Include(x => x.Tags)
            //                     .ToListAsync();
            //foreach (var m in mediaItems)
            //{
            //    if (m is Video)
            //        Console.WriteLine($"Video {m.Name}");
            //    else
            //        Console.WriteLine($"Media {m.Name}");

            //    m.Tags.ForEach(t => Console.WriteLine($"  {t.Name}"));
            //}
        }*/


        using (var db = new MediaNpgsqlContext())
        {
            var PrintMedia = (List<Media>? m) => m?.ForEach(x =>
                Console.WriteLine($"Name: {x.Name} Date: {x.DateOfCreation} Views: {x.ViewsCount}"));

            if (!db.Database.CanConnect())
                throw new InvalidOperationException("Unable to connect to database");


            // === Linq operator
            var media = await (from m in db.Media
                              where m.Description!.ToLower().Trim() == "some image"
                              select m).ToListAsync();
            PrintMedia(media);
            Console.WriteLine();

            // === Linq method
            var mediaByTags = await db.Media.Include(x => x.Tags)
                                            .Where(x => x.Tags.Select(t => t.Name.ToLower().Trim())
                                                              .Contains("tag 4"))
                                            .ToListAsync();
            PrintMedia(media);
            Console.WriteLine();

            // === Ordering
            var sortedMeida = await db.Media.OrderByDescending(x => x.DateOfCreation)
                                            .ThenBy(x => x.Name.ToLower().Trim())
                                            .ToListAsync();
            PrintMedia(sortedMeida);
            Console.WriteLine();

            // === Joining
            /*await db.RecentlyViewedMedia.AddAsync(new RecentlyViewed 
            {  
                MediaId = db.Media.First().MediaId,
                TimeOfViewing = DateTime.UtcNow
            });
            await db.SaveChangesAsync();*/
            //var mediaAndTags = await db.Media.Join(
            //    db.RecentlyViewedMedia,
            //    m => m.MediaId,
            //    h => h.MediaId,
            //    (m, h) => new 
            //    {
            //        Name = m.Name,
            //        Views = m.ViewsCount,
            //        TimeOfViewing = h.TimeOfViewing
            //    });
            var mediaAndTags = from m in db.Media
                               join h in db.RecentlyViewedMedia 
                                    on m.MediaId equals h.MediaId
                               select new
                               {
                                   Name = m.Name,
                                   Views = m.ViewsCount,
                                   TimeOfViewing = h.TimeOfViewing
                               };

            mediaAndTags.ToList().ForEach(x => Console.WriteLine($"Name {x.Name} " +
                $"Views {x.Views} Viewed at {x.TimeOfViewing}"));
            Console.WriteLine();

            // === GroupBy
            //var viewsAndMediaId = await 
            //        (from m in db.RecentlyViewedMedia
            //        group m by m.MediaId into c
            //        select new
            //        {
            //            Id = c.Key,
            //            Count = c.Count()
            //        }).ToListAsync();

            var viewsAndMediaId = db.RecentlyViewedMedia
                                       .GroupBy(x => x.MediaId)
                                       .Select(c => new
                                       {
                                           Id = c.Key,
                                           Count = c.Count()
                                       });

            viewsAndMediaId.ToList().ForEach(x =>
                Console.WriteLine($"Id: {x.Id} Count: {x.Count}"));
            Console.WriteLine();

            // === Union
            var shortNamesOrRecentlyAdded = await db.Media
                .Where(x => x.Name.Trim().Length <= 7)
                .Union(db.Media
                    .Where(x => x.DateOfCreation.Day - DateTime.UtcNow.Day <= 2))
                .ToListAsync();

            shortNamesOrRecentlyAdded.ForEach(x =>
                Console.WriteLine($"Name: {x.Name} Date: {x.DateOfCreation}"));
            Console.WriteLine();

            // === Intersect
            var shortNamesAndRecentlyAdded = await db.Media
                .Where(x => x.Name.Trim().Length <= 7)
                .Intersect(db.Media
                    .Where(x => x.DateOfCreation.Day - DateTime.UtcNow.Day <= 2))
                .ToListAsync();

            shortNamesAndRecentlyAdded.ForEach(x =>
                Console.WriteLine($"Name: {x.Name} Date: {x.DateOfCreation}"));
            Console.WriteLine();

            // === Except
            var longNamesButNotRecentlyAdded = await db.Media
                .Where(x => x.Name.Trim().Length > 7)
                .Except(db.Media
                    .Where(x => x.DateOfCreation.Day - DateTime.UtcNow.Day <= 2))
                .ToListAsync();

            longNamesButNotRecentlyAdded.ForEach(x =>
                Console.WriteLine($"Name: {x.Name} Date: {x.DateOfCreation}"));
            Console.WriteLine();

            // === Agregation
            var stats = new Dictionary<string, double>
            {
                { "average views",  db.Media.Average(x => x.ViewsCount)},
                { "max views",  db.Media.Max(x => x.ViewsCount)},
                { "min views",  db.Media.Min(x => x.ViewsCount)},

            };
            foreach (var (k, v) in stats) 
                Console.Write($"{k}: {v}\t");
            Console.WriteLine("\n");

            // === As No Tracking
            var rv = db.RecentlyViewedMedia.AsNoTracking()
                                           .FirstOrDefault();
            if(rv != null)
            {
                rv.TimeOfViewing = DateTime.UtcNow;
                await db.SaveChangesAsync();
            }
            var rvs = db.RecentlyViewedMedia.AsNoTracking();
            await rvs.ForEachAsync(x => 
                Console.WriteLine($"Id: {x.MediaId} Time:{x.TimeOfViewing}"));
            Console.WriteLine();

            // === IEnumerable 
            var stopwatch = new Stopwatch();

            stopwatch.Start();
            var mediaEnum =
                (IEnumerable<Media>)db.Media;

            var oldMediaViewCount = mediaEnum.Where(x => x.DateOfCreation.Day - DateTime.UtcNow.Day > 2).Sum(x => x.ViewsCount);
            stopwatch.Stop();
            Console.WriteLine($"{oldMediaViewCount} IEnum: {stopwatch.ElapsedMilliseconds}ms");

            stopwatch.Reset();
            stopwatch.Start();
            var mediaQuer =
                (IQueryable<Media>)db.Media;

            var oldMediaViewCount1 = mediaEnum.Where(x => x.DateOfCreation.Day - DateTime.UtcNow.Day > 2).Sum(x => x.ViewsCount);
            stopwatch.Stop();
            Console.WriteLine($"{oldMediaViewCount1} IQuer: {stopwatch.ElapsedMilliseconds}ms");
            Console.WriteLine();

            // === Procedure
            Console.Write($"{db.RecentlyViewedMedia.Count()} -> ");
            db.Database.ExecuteSqlRaw(@"CALL clear_watch_history()");
            Console.WriteLine($"{db.RecentlyViewedMedia.Count()}");

            // === Function
            var views = await db.Database
                .SqlQueryRaw<int>(
                    $"SELECT public.increase_view_count(@mediaId)",
                    new NpgsqlParameter("@mediaId", db.Media.First().MediaId))
                .ToListAsync();
            Console.WriteLine(views.First());
        }
    }
}
