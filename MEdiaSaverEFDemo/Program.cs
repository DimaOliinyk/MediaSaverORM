using MediaSaverEFDemo;
using MediaSaverEFDemo.Model.dtos;

using Newtonsoft.Json;

using System.Net;

namespace MEdiaSaverEFDemo;

using Server = HttpAsyncServer;

internal class Program
{
    //public static HttpListener listener;
    public static string url = "http://localhost:9090/";

    static async Task Main(string[] args)
    {
        
        var testData = """
            {"MediaPath":"Some New Random Path","Name":"Media 2","Description":"Desc","TagNames":["TagName 1","TagName 2"]}
            """;
        //using var db = new MediaNpgsqlContext();

        // === Adding dto ===
        //var m = DtoConverter.DtoToMediaAsync(
        //    dtoObj,
        //    await DtoConverter.DtoToMediaTagsAsync(
        //        dtoObj.TagNames,
        //        db));

        //await db.Media.AddAsync(m);
        //await db.SaveChangesAsync();

        /*foreach (var item in db.Media)
        {
            Console.WriteLine(item.Name);
        }*/

        // TODO: Generate stress and async test
        // TODO: Read db async (return json as response)

        Server.MapGet("media/", context =>
        {
            byte[] buffer = System.Text.Encoding.UTF8.GetBytes(testData);
            context.Response.ContentLength64 = buffer.Length;
            context.Response.StatusCode = (int)HttpStatusCode.OK;
            context.Response.OutputStream.Write(buffer, 0, buffer.Length);
            context.Response.OutputStream.Close();
        });
        Server.MapPut("media/", context => 
        {
            using var reader = new StreamReader(
                context.Request.InputStream, 
                context.Request.ContentEncoding);
            
            var inputData = reader.ReadToEnd();
            //Console.WriteLine("Data: " + inputData);
            var dtoObj = JsonConvert.DeserializeObject<MediaAndTagsDTO>(inputData);

            if (dtoObj is null)
            {
                context.Response.StatusCode = (int)HttpStatusCode.UnprocessableEntity;
                context.Request.InputStream.Close();
                return;
            }

            //Console.WriteLine(dtoObj.MediaPath);
            //Console.WriteLine(dtoObj.Name);
            //Console.WriteLine(dtoObj.Description);
            //foreach (var t in dtoObj.TagNames ?? [])
            //{
            //    Console.WriteLine(t);
            //}

            context.Response.StatusCode = (int)HttpStatusCode.Created;
            context.Request.InputStream.Close();
        });
        
        await Server.StartAsync(url, CancellationToken.None);
    }
}