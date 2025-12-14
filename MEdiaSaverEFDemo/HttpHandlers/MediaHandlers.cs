using MediaSaverEFDemo.Database;
using MediaSaverEFDemo.Model.dtos;
using MEdiaSaverEFDemo.Database;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Net;

namespace MediaSaverEFDemo.HttpHandlers;

public static class MediaHandlers
{
    public static async Task MediaGet(HttpListenerContext context)
    {
        using var output = context.Response.OutputStream;
        var db = SingletonDBConnection<MediaNpgsqlContext>.Connection;

        List<MediaAndTagsDTO> DTOs = new();

        await db.Media.ForEachAsync(media =>
            DTOs.Add(DtoConverter.MediaToDto(media)));

        await output.WriteAsync(
            System.Text.Encoding.UTF8.GetBytes(
                JsonConvert.SerializeObject(DTOs)));

        context.Response.StatusCode = (int)HttpStatusCode.OK;
    }

    public static async Task MediaPut(HttpListenerContext context)
    {
        using var input = context.Request.InputStream;
        using var output = context.Response.OutputStream;
        context.Response.StatusCode = (int)HttpStatusCode.UnprocessableEntity;
        var db = SingletonDBConnection<MediaNpgsqlContext>.Connection;

        using var reader = new StreamReader(
            input,
            context.Request.ContentEncoding);

        var inputData = reader.ReadToEnd();
        var dtoObj = JsonConvert.DeserializeObject<MediaAndTagsDTO>(inputData);

        if (dtoObj is null) return;

        try
        {
            var m = DtoConverter.DtoToMediaAsync(
                dtoObj,
                await DtoConverter.DtoToMediaTagsAsync(
                    dtoObj.TagNames,
                    db));

            await db.Media.AddAsync(m);
            await db.SaveChangesAsync();
            context.Response.StatusCode = (int)HttpStatusCode.Created;
        }
        catch (DbUpdateException ex)
        {
            Debug.WriteLine(ex.Message);
            return;
        }

        context.Response.StatusCode = (int)HttpStatusCode.Created;
    }
}
