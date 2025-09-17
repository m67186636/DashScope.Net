using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DashScope.Models
{
    public class CreateTextToVideoSynthesisInput {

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

    [RequestHeader("X-DashScope-Async", "enable")]
    public class CreateTextToVideoSynthesisTaskRequest:RequestBase<CreateTextToVideoSynthesisInput, VideoSynthesisParameters>
    {
    }



    public class CreateImageToVideoSynthesisInput
    {
        /// <summary>
        /// 文本提示词。支持中英文，长度不超过800个字符，每个汉字/字母占一个字符，超过部分会自动截断。
        ///当使用视频特效参数（即template不为空）时，prompt参数无效，无需填写。
        ///提示词技巧详见<seealso href="https://help.aliyun.com/zh/model-studio/text-to-video-prompt?spm=a2c4g.11186623.0.0.2bd4618cqnne0q">文生视频/图生视频Prompt指南</seealso>。
        ///示例值：一只小猫在草地上奔跑。
        /// </summary>
        public string Prompt { get; set; }
        /// <summary>
        /// 反向提示词，用来描述不希望在视频画面中看到的内容，可以对视频画面进行限制。
        /// 支持中英文，长度不超过500个字符，超过部分会自动截断。
        /// 示例值：低分辨率、错误、最差质量、低质量、残缺、多余的手指、比例不良等。
        /// </summary>
        public string NegativePrompt { get; set; }
        /// <summary>
        /// 首帧图像的URL或 Base64 编码数据。
        /// </summary>
        public string ImageUrl { get; set; }
        /// <summary>
        /// 指定视频特效模板的名称。若未填写，则表示不使用任何视频特效。
        /// 当前支持的模板：squish（解压捏捏）、flying（魔法悬浮）、carousel（时光木马）等。
        /// 不同模型支持不同的特效模板。在调用前，请务必查阅视频特效列表，避免因模板不兼容而导致调用失败。
        ///示例值：flying。
        /// </summary>
        public string Template { get; set; }
    }

    [RequestHeader("X-DashScope-Async", "enable")]
    public class CreateImageToVideoSynthesisTaskRequest : RequestBase<CreateImageToVideoSynthesisInput, VideoSynthesisParameters>
    {
    }

    public class CreateImageFrameToVideoSynthesisInput
    {
        /// <summary>
        /// 文本提示词。支持中英文，长度不超过800个字符，每个汉字/字母占一个字符，超过部分会自动截断。
        ///当使用视频特效参数（即template不为空）时，prompt参数无效，无需填写。
        ///提示词技巧详见<seealso href="https://help.aliyun.com/zh/model-studio/text-to-video-prompt?spm=a2c4g.11186623.0.0.2bd4618cqnne0q">文生视频/图生视频Prompt指南</seealso>。
        ///示例值：一只小猫在草地上奔跑。
        /// </summary>
        public string Prompt { get; set; }
        /// <summary>
        /// 反向提示词，用来描述不希望在视频画面中看到的内容，可以对视频画面进行限制。
        /// 支持中英文，长度不超过500个字符，超过部分会自动截断。
        /// 示例值：低分辨率、错误、最差质量、低质量、残缺、多余的手指、比例不良等。
        /// </summary>
        public string NegativePrompt { get; set; }
        /// <summary>
        /// 首帧图像的URL或 Base64 编码数据。
        /// </summary>
        public string FirstFrameUrl { get; set; }
        /// <summary>
        /// 尾帧图像的URL或 Base64 编码数据。
        /// </summary>
        public string LastFrameUrl { get; set; }
        /// <summary>
        /// 指定视频特效模板的名称。若未填写，则表示不使用任何视频特效。
        /// 当前支持的模板：squish（解压捏捏）、flying（魔法悬浮）、carousel（时光木马）等。
        /// 不同模型支持不同的特效模板。在调用前，请务必查阅视频特效列表，避免因模板不兼容而导致调用失败。
        ///示例值：flying。
        /// </summary>
        public string Template { get; set; }
    }
    [RequestHeader("X-DashScope-Async", "enable")]
    public class CreateImageFrameToVideoSynthesisTaskRequest : RequestBase<CreateImageFrameToVideoSynthesisInput, VideoSynthesisParameters> { 

    }


    public class CreateVideoSynthesisTaskOutput
    {
        public string TaskId { set; get; }
        public string TaskStatus { set; get; }
    }
    public class CreateVideoSynthesisTaskResponse :ResponseBase<CreateVideoSynthesisTaskOutput>
    { 
    }






    public class VideoSynthesisTaskResult : ResponseBase<VideoSynthesisTaskOutput>
    {
        public VideoUsageResult Usage { get; set; }
    }

    public class VideoSynthesisTaskOutput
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
    public class VideoUsageResult
    {
        public int VideoDuration { get; set; }
        public int VideoCount { get; set; }
        public string VideoRatio { get; set; }
    }
}
