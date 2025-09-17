using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace DashScope.Models
{
    public class RequestBase<TInput, TParameters>
        where TInput : new()
        where TParameters : new()
    {
        public string Model { get; set; }
        public TInput Input { get; set; }
        public TParameters Parameters { get; set; }
        protected RequestBase()
        {
            Input = new();
            Parameters = new();
        }
    }
    public class ResponseBase<TOutput>
    {
        public TOutput Output { get; set; }
        public string RequestId { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
    }















    public class StreamOptions
    {
        public bool IncludeUsage { get; set; } 
    }
    public class ResponseFormatOptions { 
        public const string TYPE_TEXT = "text";
        public const string TYPE_JSON = "json_object";
        public string Type { get; set; }
        public ResponseFormatOptions() {
            Type = TYPE_JSON;
        }
    }
    public class SearchOptions { 
        public bool ForcedSearch { get; set; }
        public string SearchStrategy { get; set; }
        public bool EnableSearchExtension { get; set; }
    }











    public class UsageResult
    {
        public int PromptTokens { get; set; }
        public int CompletionTokens { get; set; }
        public int TotalTokens { get; set; }
        public PromptTokensDetails PromptTokensDetails { get; set; }
    }

    public class PromptTokensDetails
    {
        public int CachedTokens { get; set; }
    }

}
