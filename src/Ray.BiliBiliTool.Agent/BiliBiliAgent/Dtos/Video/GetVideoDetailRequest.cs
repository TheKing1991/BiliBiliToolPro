using Ray.BiliBiliTool.Agent.BiliBiliAgent.Services;

namespace Ray.BiliBiliTool.Agent.BiliBiliAgent.Dtos.Video;

/// <summary>
/// 视频详情请求（WBI 签名版，移植自上游 #1239）。
/// B站对 view 接口选择性强制 WBI 校验，未带 w_rid/wts 的请求
/// 在风控触发时返回 code=-412 (request was banned)。
/// 改用 /x/web-interface/wbi/view 并携带 wts，使
/// WridEncryptionDelegatingHandler 对其进行签名。
/// </summary>
public class GetVideoDetailRequest : IWrid
{
    public string aid { get; set; } = "";

    public string? w_rid { get; set; }

    public long wts { get; set; }
}
