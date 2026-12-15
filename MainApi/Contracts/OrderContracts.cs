using MainApi.Domain;

namespace MainApi.Contracts;

public sealed class QueryBusinessGroupOrdersRequest : PagedQueryRequest
{
    public DateTime? StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public string OrderNo { get; set; } = string.Empty;

    public string ReceiverName { get; set; } = string.Empty;

    public bool? HasTrackingNumber { get; set; }

    public bool IncludeCancelledOrders { get; set; } = true;

    public string SortBy { get; set; } = "createdAtUtc";

    public string SortDirection { get; set; } = "desc";
}

public sealed class ExportOrdersRequest
{
    public long BusinessGroupId { get; set; }

    public DateTime? StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public string OrderNo { get; set; } = string.Empty;

    public string ReceiverName { get; set; } = string.Empty;

    public bool? HasTrackingNumber { get; set; }

    public bool IncludeCancelledOrders { get; set; } = true;
}

public sealed class SyncOrderTrackingNumbersRequest
{
    public DateTime? StartTime { get; set; }

    public DateTime? EndTime { get; set; }
}

public sealed class SyncOrderTrackingNumbersResponse
{
    public int TotalCount { get; set; }

    public int UpdatedCount { get; set; }
}

public sealed class DashboardOrderItemResponse
{
    public long Id { get; set; }

    public string ProductCode { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public string PriceName { get; set; } = string.Empty;

    public int UnitPrice { get; set; }

    public int LineAmount { get; set; }

    public IReadOnlyList<UploadItemPriceComponentRecord> PriceComponents { get; set; } = Array.Empty<UploadItemPriceComponentRecord>();

    public int Quantity { get; set; }
}

public class DashboardOrderSummaryResponse
{
    public long Id { get; set; }

    public string OrderNo { get; set; } = string.Empty;

    public string UploaderLoginName { get; set; } = string.Empty;

    public string ReceiverName { get; set; } = string.Empty;

    public string ReceiverMobile { get; set; } = string.Empty;

    public string ReceiverAddress { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public decimal ReceivableAmount { get; set; }

    public string TrackingNumber { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public bool IsCancelled { get; set; }

    public bool HasSpecialPrice { get; set; }

    public string SpecialPriceSummary { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public IReadOnlyList<DashboardOrderItemResponse> Items { get; set; } = Array.Empty<DashboardOrderItemResponse>();
}

public sealed class DashboardOrderDetailResponse : DashboardOrderSummaryResponse
{
    public long BusinessGroupId { get; set; }

    public string BusinessGroupName { get; set; } = string.Empty;

    public DateTime UpdatedAtUtc { get; set; }
}

public sealed class UpdateDashboardOrderRequest
{
    public decimal Amount { get; set; }

    public string ReceiverName { get; set; } = string.Empty;

    public string ReceiverAddress { get; set; } = string.Empty;

    public string ReceiverMobile { get; set; } = string.Empty;

    public string TrackingNumber { get; set; } = string.Empty;
}
