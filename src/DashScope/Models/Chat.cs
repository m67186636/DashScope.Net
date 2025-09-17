using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DashScope.Models
{
    public class ChatMessage
    {
        public const string ROLE_SYSTEM = "system";
        public const string ROLE_USER = "user";
        public const string ROLE_ASSISTANT = "assistant";
        public const string ROLE_TOOL = "tool";

        public string Role { get; set; }
        public string Content { get; set; }
        public string ReasoningContent { get; set; }
    }
    public class OcrOptions
    {
        public string Language { set; get; }
        public bool EnableItn { set; get; }
        public bool EnableLid { set; get; }
    }
    public class AsrOptions
    {
        public const string Task_TextRecognition = "text_recognition";
        public const string Task_KeyInformationExtraction = "key_information_extraction";
        public const string Task_DocumentParsing = "document_parsing";
        public const string Task_TableParsing = "table_parsing";
        public const string Task_FormulaRecognition = "formula_recognition";
        public const string Task_MultiLan = "multi_lan";
        public const string Task_AdvancedRecognition = "advanced_recognition";
        public string Task { set; get; }
        public object[] TaskConfig { set; get; }
    }
    public class ChatParameters
    {

        public float? Temperature { set; get; }
        public float? TopP { set; get; }
        public int? TopK { set; get; }
        public bool? EnableThinking { set; get; }
        public int? ThinkingBudget { set; get; }
        public float? RepetitionPenalty { set; get; }
        public float? PresencePenalty { set; get; }
        public bool? VlHighResolutionImages { set; get; }
        public bool? VlEnableImageHwOutput { set; get; }
        public OcrOptions OcrOptions { set; get; }
        public int? MaxInputTokens { set; get; }
        public int? MaxTokens { set; get; }
        public int? Seed { set; get; }

        public bool Stream { get; set; }
        public bool? IncrementalOutput { get; set; }
        public ResponseFormatOptions ResponseFormat { set; get; }

        public string OutputFormat { set; get; }

        public string ResultFormat { set; get; }

        public bool? Logprobs { set; get; }
        public int? TopLogprobs { set; get; }
        public int? N { set; get; }
        public string Stop { set; get; }
        public object[] Tools { set; get; }
        public object ToolChoice { set; get; }

        public bool? ParallelToolCalls { set; get; }
        public object TranslationOptions { set; get; }
        public bool? EnableSearch { set; get; }
        public SearchOptions SearchOptions { set; get; }
        public AsrOptions AsrOptions { set; get; }
        public ChatParameters() {
            ResultFormat = "message";
        }
    }
    public class ChatInput
    {
        public List<ChatMessage> Messages { get; set; }
        public ChatInput()
        {
            Messages = new();
        }
    }
    public class ChatRequest: RequestBase<ChatInput,ChatParameters>
    {
        public void AddMessage(string role, string content)
        {
            Input.Messages.Add(new ChatMessage { Role = role, Content = content });
        }
        public void AddSystemMessage(string content)
        {
            AddMessage(ChatMessage.ROLE_SYSTEM, content);
        }
        public void AddAssistantMessage(string content)
        {
            AddMessage(ChatMessage.ROLE_ASSISTANT, content);
        }
        public void AddUserMessage(string content)
        {
            AddMessage(ChatMessage.ROLE_USER, content);
        }
    }
    public class ChatResponse
    {
        public string StatusCode { get; set; }
        public string RequestId { get; set; }
        public string Code { get; set; }
        public ChatOutput Output{ set; get; }
        public UsageResult Usage { get; set; }
    }
    public class ChatOutput
    {
        public string Text { set; get; }
        public string FinishReason { set; get; }
        public ChoiceResult[] Choices { set; get; }
        public SearchInfoResult SearchInfo { set; get; }
    }

    public class SearchInfoResult
    {
        public SearchResult[] SearchResults { set; get; }
        public ExtraToolInfo[] ExtraToolInfo { set; get; }
    }

    public class ExtraToolInfo
    {
        public string Tool { set; get; }
        public string Result { set; get; }
    }

    public class SearchResult
    {
        public string SiteName { set; get; }
        public string Icon { set; get; }
        public int Index { set; get; }
        public string Title { set; get; }
        public string Url { set; get; }
    }

    public class LogprobsResult
    {
        public object[] Content { set; get; }
    }

    public class ChoiceResult
    {
        public ChatMessage Message { get; set; }
        public string FinishReason { get; set; }
        public LogprobsResult Logprobs { get; set; }
    }


}
