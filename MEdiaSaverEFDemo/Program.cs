using MediaSaverEFDemo;
using MediaSaverEFDemo.Database;
using MediaSaverEFDemo.DBManipulation;
using MediaSaverEFDemo.HttpHandlers;
using MediaSaverEFDemo.Migrations;
using MediaSaverEFDemo.Model.dtos;
using MEdiaSaverEFDemo.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Newtonsoft.Json;

namespace MEdiaSaverEFDemo;

using Server = HttpAsyncServer;

internal class Program
{
    public static string url = "http://localhost:9090/";

    static async Task Main(string[] args)
    {
        // TODO: Generate stress and async test

        DatabaseObjectGenerator.GenerateMediaInstances(
            SingletonDBConnection<MediaNpgsqlContext>.Connection,
            10);

        await SingletonDBConnection<MediaNpgsqlContext>.Connection
            .Media
            .ForEachAsync(x => Console.WriteLine(
                JsonConvert.SerializeObject(
                    DtoConverter.MediaToDto(x))));

        //Server.MapGet("media/", MediaHandlers.MediaGet);
        //Server.MapPut("media/", MediaHandlers.MediaPut);
        //Server.MapGet("tags/", TagHandlers.TagGet);

        //await Server.StartAsync(url, CancellationToken.None);
    }
}