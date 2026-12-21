#nullable enable
using System.Text.Json;
using SillyMIDI.MusicAssistant.Models;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Responses;

public sealed class ArtistTypeListResponse : ResponseBase<List<ArtistType>> { }
public sealed class AudioAnalysisCoverageResponse : ResponseBase<AudioAnalysisCoverage> { }
public sealed class CalibrationPlayerListResponse : ResponseBase<List<CalibrationPlayer>> { }
public sealed class CalibrationResultResponse : ResponseBase<CalibrationResult> { }
public sealed class CalibrationSessionStateResponse : ResponseBase<CalibrationSessionState> { }
public sealed class CatalogRecommendationListResponse : ResponseBase<List<CatalogRecommendation>> { }
public sealed class CommunityProviderListResponse : ResponseBase<List<CommunityProvider>> { }
public sealed class CommunityProviderResponse : ResponseBase<CommunityProvider> { }
public sealed class ConfigActionResultResponse : ResponseBase<ConfigActionResult> { }
public sealed class ConfigEntryListResponse : ResponseBase<List<ConfigEntry>> { }
public sealed class CoreConfigListResponse : ResponseBase<List<CoreConfig>> { }
public sealed class CoreConfigResponse : ResponseBase<CoreConfig> { }
public sealed class DashboardDeviceListResponse : ResponseBase<List<DashboardDevice>> { }
public sealed class DashboardSessionListResponse : ResponseBase<List<DashboardSession>> { }
public sealed class DictSpeakerChannelListResponse : ResponseBase<Dictionary<string, List<SpeakerChannel>>> { }
public sealed class DictstringListResponse : ResponseBase<Dictionary<string, List<string>>> { }
public sealed class DictstringResponse : ResponseBase<Dictionary<string, string>> { }
public sealed class DistributionItemListResponse : ResponseBase<List<DistributionItem>> { }
public sealed class doubleResponse : ResponseBase<double?> { }
public sealed class DSPConfigPresetListResponse : ResponseBase<List<DSPConfigPreset>> { }
public sealed class DSPConfigPresetResponse : ResponseBase<DSPConfigPreset> { }
public sealed class DSPConfigResponse : ResponseBase<DSPConfig> { }
public sealed class EngineInfoListResponse : ResponseBase<List<EngineInfo>> { }
public sealed class EngineUsageListResponse : ResponseBase<List<EngineUsage>> { }
public sealed class HassControlEntitySearchResultResponse : ResponseBase<HassControlEntitySearchResult> { }
public sealed class HeatmapPointListResponse : ResponseBase<List<HeatmapPoint>> { }
public sealed class ItemMappingListResponse : ResponseBase<List<ItemMapping>> { }
public sealed class JsonElementListResponse : ResponseBase<List<JsonElement>> { }
public sealed class ListeningTimeItemListResponse : ResponseBase<List<ListeningTimeItem>> { }
public sealed class MediaItemBookmarkListResponse : ResponseBase<List<MediaItemBookmark>> { }
public sealed class MediaItemPaletteResponse : ResponseBase<MediaItemPalette> { }
public sealed class PlayerConfigListResponse : ResponseBase<List<PlayerConfig>> { }
public sealed class PlayerConfigResponse : ResponseBase<PlayerConfig> { }
public sealed class PlayerQueueConfigListResponse : ResponseBase<List<PlayerQueueConfig>> { }
public sealed class PlayerQueueConfigResponse : ResponseBase<PlayerQueueConfig> { }
public sealed class PodcastEpisodeListResponse : ResponseBase<List<PodcastEpisode>> { }
public sealed class ProviderConfigListResponse : ResponseBase<List<ProviderConfig>> { }
public sealed class ProviderConfigResponse : ResponseBase<ProviderConfig> { }
public sealed class RemoteAccessInfoResponse : ResponseBase<RemoteAccessInfo> { }
public sealed class RoleListResponse : ResponseBase<List<Role>> { }
public sealed class RoleResponse : ResponseBase<Role> { }
public sealed class SetupFlowStepResponse : ResponseBase<SetupFlowStep> { }
public sealed class SingleProviderManifestResponse : ResponseBase<ProviderManifest> { }
public sealed class SortOptionInfoListResponse : ResponseBase<List<SortOptionInfo>> { }
public sealed class SourceFolderResponse : ResponseBase<SourceFolder> { }
public sealed class SourceListListResponse : ResponseBase<List<SourceList>> { }
public sealed class StorageInfoResponse : ResponseBase<StorageInfo> { }
public sealed class StorageLocationResponse : ResponseBase<StorageLocation> { }
public sealed class StreamServerInfoResponse : ResponseBase<StreamServerInfo> { }
public sealed class TimeSeriesPointListResponse : ResponseBase<List<TimeSeriesPoint>> { }
public sealed class TopItemResultListResponse : ResponseBase<List<TopItemResult>> { }
public sealed class TrackListResponse : ResponseBase<List<Track>> { }
public sealed class UserListResponse : ResponseBase<List<User>> { }
public sealed class UserSummaryListResponse : ResponseBase<List<UserSummary>> { }
