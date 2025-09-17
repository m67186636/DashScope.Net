using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DashScope.Models
{
    [RequestHeader("X-DashScope-Async", "enable")]
    public class CreateImageToVideoTaskRequest : RequestBase<VideoSynthesisInput, VideoSynthesisParameters>
    {
    }

    internal class RequestHeaderAttribute : Attribute
    {
        public string Key { get; }
        public string Value { get; }
        public RequestHeaderAttribute(string key, string value)
        {
            Key = key;
            Value = value;
        }
    }

    public class VideoSynthesisInput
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

    public class VideoSynthesisParameters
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
    public class CreateImageToVideoTaskResponse:ResponseBase<CreateImageToVideoTaskOutput>
    {
    }

    public class CreateImageToVideoTaskOutput
    {
        public string TaskId { set; get; }
        public string TaskStatus { set; get; }
    }
}
