using PatternPractice;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Введите ссылку на YouTube-видео:");
        string url = Console.ReadLine();

        var videoService = new VideoService();
        var invoker = new CommandInvoker();

        var infoCommand = new GetVideoInfoCommand(videoService, url);
        var downloadCommand = new DownloadVideoCommand(videoService, url);

        await invoker.RunCommandAsync(infoCommand);
        await invoker.RunCommandAsync(downloadCommand);

        Console.WriteLine("Готово!");
    }
}

