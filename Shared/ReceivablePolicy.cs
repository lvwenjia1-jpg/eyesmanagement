namespace EyesManagement.Shared;

/// <summary>
/// 实付 → 应收 的唯一换算规则：应收 = 实付 × 0.923（四舍五入保留 2 位小数）。
/// 客户端（录入联动、万里牛上传）与 MainApi（预估、建单兜底、历史回填）都引用这里，
/// 调整比例只改 <see cref="Ratio"/> 一处。该文件通过 csproj 的 Compile Link 链接进两个项目。
/// </summary>
public static class ReceivablePolicy
{
    public const decimal Ratio = 0.923m;

    public static decimal Calculate(decimal actualPaidAmount) =>
        Math.Round(actualPaidAmount * Ratio, 2, MidpointRounding.AwayFromZero);
}
