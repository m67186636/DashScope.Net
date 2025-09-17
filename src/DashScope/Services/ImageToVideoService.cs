using DashScope.Models;
using DashScope.Options;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DashScope.Services
{
    internal class ImageToVideoService : AliyunServiceBase
    {
        public ImageToVideoService(IOptionsMonitor<DashScopeOptions> optionsMonitor) : base(optionsMonitor)
        {
        }
        public async Task<CreateImageToVideoTaskResponse> CreateImageToVideoTaskRequestAsync(CreateImageToVideoTaskRequest request)
        {
            var response = await PostAsync<CreateImageToVideoTaskResponse>("https://dashscope.aliyuncs.com/api/v1/services/aigc/video-generation/video-synthesis", request,
                preRequest: httpClient =>
                {
                    httpClient.DefaultRequestHeaders.Add("X-DashScope-Async", "enable");
                });
            return response;
        }
    }
}
