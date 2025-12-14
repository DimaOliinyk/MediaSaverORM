using MediaSaverEFDemo.Database;
using MEdiaSaverEFDemo.Database;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Net;

namespace MediaSaverEFDemo.HttpHandlers;

public static class TagHandlers
{
    public static async Task TagGet(HttpListenerContext context)
    {
        using var output = context.Response.OutputStream;
        var db = SingletonDBConnection<MediaNpgsqlContext>.Connection;

        await output.WriteAsync(
            System.Text.Encoding.UTF8.GetBytes(
                JsonConvert.SerializeObject(
                    await db.Tags.Select(tag => tag.Name)
                                 .ToListAsync())));

        context.Response.StatusCode = (int)HttpStatusCode.OK;
    }
}
