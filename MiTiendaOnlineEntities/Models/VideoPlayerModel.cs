namespace MiTiendaOnlineEntities.Models; 
public class VideoPlayerModel
{
    public string PlayerId { get; set; } = $"videoPlayer_{Guid.NewGuid()}";
    public List<VideoSource> Sources { get; set; }
    public bool ShowControls { get; set; } = true;
    public bool AutoPlay { get; set; } = false;
}

public class VideoSource
{
    public string Url { get; set; }
    public string Type { get; set; }
    public string Quality { get; set; }
}