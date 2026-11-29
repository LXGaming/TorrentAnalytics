using System.Text.Json.Serialization;
using LXGaming.Common.Text.Json.Serialization.Converters;

namespace LXGaming.TorrentAnalytics.Services.QBittorrent.Models;

[JsonConverter(typeof(StringEnumConverter<ShareLimitsMode>))]
public enum ShareLimitsMode {

    [JsonPropertyName("Default")]
    Default = -1,

    [JsonPropertyName("MatchAny")]
    MatchAny = 0,

    [JsonPropertyName("MatchAll")]
    MatchAll = 1
}