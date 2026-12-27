using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Jellyfin.Plugin.ConnectionTest.Api;

/// <summary>Streams <c>length</c> bytes by repeating a chunk.</summary>
public class FileCallbackResult : ActionResult
{
    private readonly long _length;
    private readonly byte[] _chunk;

    public FileCallbackResult(long length, byte[] chunk)
    {
        _length = length;
        _chunk = chunk;
    }

    public override async Task ExecuteResultAsync(ActionContext context)
    {
        var response = context.HttpContext.Response;
        response.ContentType = "application/octet-stream";
        response.ContentLength = _length;
        var remaining = _length;
        while (remaining > 0)
        {
            var n = (int)Math.Min(remaining, _chunk.Length);
            await response.Body.WriteAsync(_chunk.AsMemory(0, n), context.HttpContext.RequestAborted).ConfigureAwait(false);
            remaining -= n;
        }
    }
}
