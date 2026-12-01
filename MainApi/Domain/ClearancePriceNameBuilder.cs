using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace MainApi.Domain;

/// <summary>
/// 生成清仓规则的 price_name。
/// price_name 同时承担唯一键与展示标签两个职责，因此超长时不能从尾部硬截断，
/// 否则副数、金额、款数会一并丢失，键值也失去可解析性。
/// 这里改为压缩型号清单并保留尾部参数，长度未超限时输出与历史格式完全一致。
/// </summary>
public static class ClearancePriceNameBuilder
{
    /// <summary>与 order_price_rules.price_name 的字段长度保持一致。</summary>
    public const int MaxLength = 256;

    private const int CompactModelPreviewCount = 2;
    private const int CompactHashLength = 12;
    private const string SelectionSummarySeparator = "+";
    private const string ModelSeparator = "\u3001";
    private const string Ellipsis = "...";

    private static readonly StringComparer TokenComparer =
        StringComparer.Create(CultureInfo.GetCultureInfo("zh-CN"), false);

    /// <summary>
    /// 与 PriceRulesController 的归一化口径保持一致：去空、去重、按规格/型号排序。
    /// 顺序必须稳定，否则同一选择集会生成不同的 price_name，导致唯一键失配。
    /// </summary>
    public static List<ClearanceRuleSelection> Normalize(IEnumerable<ClearanceRuleSelection> selections)
    {
        return selections
            .Select(selection => new ClearanceRuleSelection
            {
                SpecificationToken = selection.SpecificationToken?.Trim() ?? string.Empty,
                ModelToken = selection.ModelToken?.Trim() ?? string.Empty
            })
            .Where(selection => !string.IsNullOrWhiteSpace(selection.SpecificationToken) &&
                                !string.IsNullOrWhiteSpace(selection.ModelToken))
            .GroupBy(
                selection => $"{selection.SpecificationToken}||{selection.ModelToken}",
                StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .OrderBy(selection => selection.SpecificationToken, TokenComparer)
            .ThenBy(selection => selection.ModelToken, TokenComparer)
            .ToList();
    }

    public static string Build(IReadOnlyList<ClearanceRuleSelection> selections, int requiredQuantity, int priceValue)
    {
        // 自行归一化，不依赖调用方。Build 的输出直接当唯一键用，
        // 一旦传入顺序不同就会生成不同的 key，进而在 upsert 时新增重复规则。
        selections = Normalize(selections);

        var fullName = $"\u6e05\u4ed3 / {BuildSelectionSummary(selections, int.MaxValue)} / {requiredQuantity}\u526f / {priceValue}\u5143";
        if (fullName.Length <= MaxLength)
        {
            return fullName;
        }

        var modelCount = selections.Count;
        var hash = BuildHash(fullName);

        var compactName = $"\u6e05\u4ed3 / {BuildSelectionSummary(selections, CompactModelPreviewCount)} / {requiredQuantity}\u526f / {priceValue}\u5143 / {modelCount}\u6b3e / {hash}";
        if (compactName.Length <= MaxLength)
        {
            return compactName;
        }

        // 规格数量极多时的退化形态：只保留规格和计数，仍然可解析、可区分。
        var specificationSummary = string.Join(
            SelectionSummarySeparator,
            selections
                .Select(selection => selection.SpecificationToken)
                .Distinct(StringComparer.OrdinalIgnoreCase));
        var specificationName = $"\u6e05\u4ed3 / {specificationSummary} / {requiredQuantity}\u526f / {priceValue}\u5143 / {modelCount}\u6b3e / {hash}";
        if (specificationName.Length <= MaxLength)
        {
            return specificationName;
        }

        // 最后兜底：即便规格名本身装不下，也要保住尾部的副数/金额/款数/hash，
        // 否则前端正则解析失败，会退化成整段原始字符串铺满界面。
        var suffix = $" / {requiredQuantity}\u526f / {priceValue}\u5143 / {modelCount}\u6b3e / {hash}";
        var headBudget = MaxLength - suffix.Length - Ellipsis.Length;
        if (headBudget <= 0)
        {
            return suffix.TrimStart(' ', '/');
        }

        return $"{TrimToBudget(specificationSummary, headBudget)}{Ellipsis}{suffix}";
    }

    /// <summary>按 UTF-16 长度裁剪，但不会切断代理对（emoji 等）。</summary>
    private static string TrimToBudget(string value, int budget)
    {
        if (value.Length <= budget)
        {
            return value;
        }

        var length = budget;
        if (length > 0 && char.IsHighSurrogate(value[length - 1]))
        {
            length--;
        }

        return value[..length];
    }

    private static string BuildSelectionSummary(IReadOnlyList<ClearanceRuleSelection> selections, int previewCount)
    {
        var isPreview = previewCount != int.MaxValue;

        return string.Join(
            SelectionSummarySeparator,
            selections
                .GroupBy(selection => selection.SpecificationToken, StringComparer.OrdinalIgnoreCase)
                .Select(group =>
                {
                    var modelTokens = group.Select(selection => selection.ModelToken);
                    if (isPreview)
                    {
                        modelTokens = modelTokens.Take(previewCount);
                    }

                    var modelText = string.Join(ModelSeparator, modelTokens);
                    if (isPreview)
                    {
                        modelText = $"{modelText}{ModelSeparator}{Ellipsis}";
                    }

                    return $"{group.Key}({modelText})";
                }));
    }

    private static string BuildHash(string value)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)))[..CompactHashLength];
    }
}
