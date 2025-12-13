using BenchmarkDotNet.ConsoleArguments.ListBenchmarks;
using MEdiaSaverEFDemo.Database;
using MEdiaSaverEFDemo.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace MediaSaverEFDemo.Model.dtos;

public class MediaAndTagsDTO
{
    public string MediaPath { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public HashSet<string> TagNames { get; set; }
}

public static class DtoConverter
{
    public static MediaAndTagsDTO MediaToDto(Media m) =>
        new MediaAndTagsDTO
        {
            MediaPath = m.MediaPath,
            Name = m.Name,
            Description = m.Description,
            TagNames = [.. m.Tags.Select(x => x.Name)]          // New Syntax :O
        };

    public static async Task<List<MediaTag>> DtoToMediaTagsAsync(IEnumerable<string> tagNames, MediaNpgsqlContext db)
    {
        if (!db.Database.CanConnect())
            throw new InvalidOperationException("Unable to connect to database");

        var existingTags = await db.Tags.Where(x =>
                tagNames.Contains(x.Name))
            .ToListAsync();

        var newTags = tagNames.Except(
                db.Tags.Select(x => x.Name))
            .Select(x => new MediaTag { TagId = Guid.NewGuid(), Name = x })
            .ToList();
        await db.Tags.AddRangeAsync(newTags);

        return existingTags.Concat(newTags).ToList();
    }

    public static Media DtoToMediaAsync(MediaAndTagsDTO dto, List<MediaTag> convertedMediaTags) 
    {
        return new Media()
        {
            Name = dto.Name,
            Description = dto.Description,
            DateOfCreation = DateTime.UtcNow,
            MediaPath = dto.MediaPath,
            ViewsCount = 0,
            Tags = convertedMediaTags
        };
    }

    //var dtoJson = new MediaAndTagsDTO()
        //{
        //    Name = "Media 1",
        //    Description = "Desc",
        //    MediaPath = "Some Random Path",
        //    TagNames = new HashSet<string>
        //    {
        //        "TagName 1",
        //        "TagName 2"
        //    }
        //};

        //Console.WriteLine(JsonConvert.SerializeObject(dtoJson));
        
        //var testData = """
        //    {"MediaPath":"Some Random Path","Name":"Media 1","Description":"Desc","TagNames":["TagName 1","TagName 2"]}
        //    """;

        //var dtoObj = JsonConvert.DeserializeObject<MediaAndTagsDTO>(testData);
        //if (dtoObj is null)
        //{
        //    Console.WriteLine("Error");
        //    throw new Exception();
        //}
        //Console.WriteLine(dtoObj.MediaPath);
        //Console.WriteLine(dtoObj.Name);
        //Console.WriteLine(dtoObj.Description);
        //foreach (var t in dtoObj.TagNames)
        //{
        //    Console.WriteLine(t);
        //}
}
