using DashScope.Models;
using DashScope.Options;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DashScope.Services
{
    public interface IChatService
    {
        /// <summary>
        /// <seealso href="https://help.aliyun.com/zh/model-studio/use-qwen-by-calling-api?spm=a2c4g.11186623.help-menu-2400256.d_2_1_0.6e227297I2zi1r#a9b7b197e2q2v"/>
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<ChatResponse> ChatAsync(ChatRequest request);
        /// <summary>
        /// <seealso href="https://help.aliyun.com/zh/model-studio/use-qwen-by-calling-api?spm=a2c4g.11186623.help-menu-2400256.d_2_1_0.6e227297I2zi1r#a9b7b197e2q2v"/>
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        IAsyncEnumerable<ChatResponse> StreamChatAsync(ChatRequest request);
    }

    internal class ChatService : AliyunServiceBase, IChatService
    {
        private const string Url = "https://dashscope.aliyuncs.com/api/v1/services/aigc/text-generation/generation";
        public ChatService(IOptionsMonitor<DashScopeOptions> optionsMonitor) : base(optionsMonitor)
        {
        }


        public async Task<ChatResponse> ChatAsync(ChatRequest request)
        {
            var response = await PostAsync<ChatResponse>(Url, request);
            return response;
        }


        public IAsyncEnumerable<ChatResponse> StreamChatAsync(ChatRequest request)
        {
            request.Parameters.IncrementalOutput = true;
            var response = SSEPostAsync<ChatResponse>(Url, request);
            return response;
        }
    }
}
