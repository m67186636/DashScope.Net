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
    internal interface ITextToVideoService
    {
        Task<CreateTextToVideoTaskResponse> CreateText2VideoTaskAsync(CreateTextToVideoTaskRequest request);
        Task<TextToVideoTaskResult> GetText2VideoAsync(string taskId);
    }

    internal class TextToVideoService : AliyunServiceBase, ITextToVideoService
    {
        public TextToVideoService(IOptionsMonitor<DashScopeOptions> optionsMonitor) : base(optionsMonitor)
        {
        }
        public async Task<CreateTextToVideoTaskResponse> CreateText2VideoTaskAsync(CreateTextToVideoTaskRequest request)
        {
            var response = await PostAsync<CreateTextToVideoTaskResponse>("https://dashscope.aliyuncs.com/api/v1/services/aigc/video-generation/video-synthesis", request);
            return response;
        }
        public async Task<TextToVideoTaskResult> GetText2VideoAsync(string taskId)
        {
            var response = await GetAsync<TextToVideoTaskResult>("https://dashscope.aliyuncs.com/api/v1/tasks/" + taskId);
            return response;
        }
    }
}
