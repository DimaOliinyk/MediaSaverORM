using System.Diagnostics;
using System.Net;

namespace MediaSaverEFDemo;
using HttpContextProcessor = Action<HttpListenerContext>;

public struct MethodPrefixKey 
{
    public string Method { get; set; }
    public string Prefix { get; set; }
}

public static class HttpAsyncServer
{
    static Dictionary<MethodPrefixKey, HttpContextProcessor> _requestProcessors = [];

    public static void MapGet(string prefix, HttpContextProcessor requestProcessor) =>
        _requestProcessors.Add(new MethodPrefixKey 
        { 
            Method = "GET", 
            Prefix = prefix
        }, requestProcessor);

    public static void MapPut(string prefix, HttpContextProcessor requestProcessor) =>
        _requestProcessors.Add(new MethodPrefixKey
        {
            Method = "PUT",
            Prefix = prefix
        }, requestProcessor);

    public static void MapPost(string prefix, HttpContextProcessor requestProcessor) =>
        _requestProcessors.Add(new MethodPrefixKey
        {
            Method = "POST",
            Prefix = prefix
        }, requestProcessor);

    public static void MapDelete(string prefix, HttpContextProcessor requestProcessor) =>
        _requestProcessors.Add(new MethodPrefixKey
        {
            Method = "DELETE",
            Prefix = prefix
        }, requestProcessor);


    private static HttpListener _listener = new();

    public static async Task StartAsync(string url, CancellationToken token) 
    {
        foreach (var methodAndPrefix in _requestProcessors.Keys)
        {
            _listener.Prefixes.Add(url + methodAndPrefix.Prefix);
        }
        _listener.Start();
        Debug.WriteLine($"Listening on {url}");

        while(true)
        {
            await ProcessRequest(token);
        }
    }

    private static async Task ProcessRequest(CancellationToken token) 
    {
        var context = _listener.GetContext();
        try
        {
            Task t = new Task(() =>
                _requestProcessors[
                    new MethodPrefixKey
                    {
                        Method = context.Request.HttpMethod,
                        Prefix = context.Request.RawUrl![1..]
                    }]?.Invoke(context));
            t.Start();

            await t.WaitAsync(token);
        }
        catch (KeyNotFoundException ex)
        {
            context.Response.StatusCode = (int)HttpStatusCode.MethodNotAllowed;
            Debug.WriteLine(ex.Message);
        }
        catch (NullReferenceException ex)
        {
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            Debug.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            Debug.WriteLine(ex.Message);
        }
        finally
        {
            context.Response.OutputStream.Close();
        }
    }
}
