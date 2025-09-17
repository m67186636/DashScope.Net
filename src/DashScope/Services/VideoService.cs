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
    internal class VideoService:AliyunServiceBase
    {
        public VideoService(IOptionsMonitor<DashScopeOptions> optionsMonitor) : base(optionsMonitor)
        {
        }

        public async Task<CreateVideoSynthesisTaskResponse> CreateTextToVideoSynthesisTaskAsync(CreateTextToVideoSynthesisTaskRequest request)
        {
            var response = await PostAsync<CreateVideoSynthesisTaskResponse>("https://dashscope.aliyuncs.com/api/v1/services/aigc/video-generation/video-synthesis", request);
            return response;
        }
        public async Task<CreateVideoSynthesisTaskResponse> CreateImageToVideoSynthesisTaskAsync(CreateImageToVideoSynthesisTaskRequest request)
        {
            var response = await PostAsync<CreateVideoSynthesisTaskResponse>("https://dashscope.aliyuncs.com/api/v1/services/aigc/video-generation/video-synthesis", request);
            return response;
        }
        public async Task<CreateVideoSynthesisTaskResponse> CreateImageFrameToVideoSynthesisTaskAsync(CreateImageFrameToVideoSynthesisTaskRequest request)
        {
            var response = await PostAsync<CreateVideoSynthesisTaskResponse>("https://dashscope.aliyuncs.com/api/v1/services/aigc/image2video/video-synthesis", request);
            return response;
        }




        public async Task<VideoSynthesisTaskResult> GetText2VideoAsync(string taskId)
        {
            var response = await GetAsync<VideoSynthesisTaskResult>("https://dashscope.aliyuncs.com/api/v1/tasks/" + taskId);
            return response;
        }
    }
}
