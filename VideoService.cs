using YoutubeExplode;
using YoutubeExplode.Converter;

namespace PatternPractice
{
    public class VideoService
    {
        private readonly YoutubeClient _client;

        public VideoService()
        {
            _client = new YoutubeClient();
        }

        public async Task GetVideoInfoAsync(string url)
        {
            var video = await _client.Videos.GetAsync(url);

            Console.WriteLine($"Название: {video.Title}");
            Console.WriteLine($"Описание: {video.Description}");
        }

        public async Task DownloadVideoAsync(string url)
        {
            var video = await _client.Videos.GetAsync(url);
            var fileName = $"{video.Title}.mp4";

            await _client.Videos.DownloadAsync(
                url,
                fileName,
                builder => builder.SetPreset(ConversionPreset.UltraFast)
            );

            Console.WriteLine("Видео успешно скачано!");
        }
    }
}
