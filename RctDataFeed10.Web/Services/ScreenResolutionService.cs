namespace RctDataFeed10.Web.Services;

using Microsoft.JSInterop;
using RctDataFeed10.Shared.Services;
using System.Threading.Tasks;

public class ScreenResolutionService : IScreenResolutionService
{
    private readonly IJSRuntime _jsRuntime;

    public ScreenResolutionService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task<(int width, int height)> GetScreenResolutionAsync()
    {
        var resolution = await _jsRuntime.InvokeAsync<ScreenResolution>("getScreenResolution");
        return (resolution.Width, resolution.Height);
    }

    private class ScreenResolution
    {
        public int Width { get; set; }
        public int Height { get; set; }
    }
}
