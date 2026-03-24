using System.Threading.Tasks;

namespace AntigravityVideoDownloader.Services
{
    public static class PlatformFactory
    {
        private static YoutubePlatform _youtubePlatform;
        private static TwitchPlatform _twitchPlatform;
        private static KickPlatform _kickPlatform;

        public static async Task<IVideoPlatform> GetPlatformAsync(string url)
        {
            if (url.Contains("youtube.com") || url.Contains("youtu.be"))
            {
                if (_youtubePlatform == null)
                {
                    _youtubePlatform = new YoutubePlatform();
                    await _youtubePlatform.InitializeAsync();
                }
                return _youtubePlatform;
            }

            if (url.Contains("twitch.tv"))
            {
                if (_twitchPlatform == null)
                {
                    _twitchPlatform = new TwitchPlatform();
                    await _twitchPlatform.InitializeAsync();
                }
                return _twitchPlatform;
            }

            if (url.Contains("kick.com"))
            {
                if (_kickPlatform == null)
                {
                    _kickPlatform = new KickPlatform();
                    await _kickPlatform.InitializeAsync();
                }
                return _kickPlatform;
            }

            // Fallback to youtube-dl which supports many sites anyway
            if (_youtubePlatform == null)
            {
                _youtubePlatform = new YoutubePlatform();
                await _youtubePlatform.InitializeAsync();
            }
            return _youtubePlatform;
        }
    }
}
