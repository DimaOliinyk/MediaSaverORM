using MediaSaverEFDemo;
using MediaSaverEFDemo.Database;
using MediaSaverEFDemo.HttpHandlers;
using MediaSaverEFDemo.Model.dtos;
using MEdiaSaverEFDemo.Database;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Data.Common;
using System.Diagnostics;
using System.Net;

namespace MEdiaSaverEFDemo;

using Server = HttpAsyncServer;

internal class Program
{
    public static string url = "http://localhost:9090/";

    static async Task Main(string[] args)
    {
        // TODO: Generate stress and async test

        Server.MapGet("media/", MediaHandlers.MediaGet);
        Server.MapPut("media/", MediaHandlers.MediaPut);
        Server.MapGet("tags/", TagHandlers.TagGet);
        
        await Server.StartAsync(url, CancellationToken.None);
    }
}