using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatternPractice
{
    public class DownloadVideoCommand : ICommand
    {
        private readonly VideoService _service;
        private readonly string _url;

        public DownloadVideoCommand(VideoService service, string url)
        {
            _service = service;
            _url = url;
        }

        public async Task ExecuteAsync()
        {
            await _service.DownloadVideoAsync(_url);
        }
    }
}
