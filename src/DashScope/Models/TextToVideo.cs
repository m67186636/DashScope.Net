using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DashScope.Models
{


    public class TextToVideoInput
    {
        /// <summary>
        /// 视频描述文本
        /// </summary>
        public string Prompt { get; set; }
        /// <summary>
        /// 文本提示词。支持中英文，长度不超过800个字符，每个汉字/字母占一个字符，超过部分会自动截断。
        ///示例值：一只小猫在月光下奔跑
        ///提示词的使用技巧请参见<seealso href="https://help.aliyun.com/zh/model-studio/text-to-video-prompt?spm=a2c4g.11186623.0.0.204b4b3ehii5Ri">文生视频/图生视频Prompt指南</seealso>。
        /// </summary>
        public string NegativePrompt { get; set; }
    }

    public class TextToVideoParameters
    {

        /// <summary>
        /// 用于指定视频分辨率，格式为宽*高。
        /// </summary>
        public string Size { get; set; }
        /// <summary>
        /// 视频生成时长，单位为秒。当前参数值固定为5，且不支持修改。模型将始终生成5秒时长的视频。
        /// </summary>
        public int? Duration { get; set; }
        /// <summary>
        /// 是否开启prompt智能改写。开启后使用大模型对输入prompt进行智能改写。对于较短的prompt生成效果提升明显，但会增加耗时。
        /// </summary>
        public bool? PromptExtend { get; set; }

        /// <summary>
        /// 随机数种子，用于控制模型生成内容的随机性。取值范围为[0, 2147483647]
        /// 如果不提供，则算法自动生成一个随机数作为种子。如果希望生成内容保持相对稳定，可以使用相同的seed参数值。
        /// </summary>
        public int? Seed { get; set; }

        /// <summary>
        /// 是否添加水印标识，水印位于图片右下角，文案为“AI生成”。
        /// </summary>
        public bool? Watermark { get; set; }
    }
    [RequestHeader("X-DashScope-Async", "enable")]
    public class CreateTextToVideoTaskRequest:RequestBase<TextToVideoInput, TextToVideoParameters>
    {
    }
    public class CreateTextToVideoTaskResponse
    {
        public CreateTextToVideoTaskOutput Output { get; set; }
        public string RequestId { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
    }

    public class CreateTextToVideoTaskOutput
    {
        public string TaskId { set; get; }
        public string TaskStatus { set; get; }
    }

    public class TextToVideoTaskResult
    {
        public TextToVideoTaskOutput Output { get; set; }
        public string RequestId { get; set; }
        public VideoUsageResult Usage { get; set; }
    }


    public class TextToVideoTaskOutput
    {
        public string TaskId { set; get; }
        public string TaskStatus { set; get; }
        public string SubmitTime { set; get; }
        public string ScheduledTime { set; get; }
        public string EndTime { set; get; }
        public string VideoUrl { set; get; }
        public string OrigPrompt { set; get; }
        public string ActualPrompt { set; get; }
        public string Code { set; get; }
        public string Message { set; get; }
    }
}
