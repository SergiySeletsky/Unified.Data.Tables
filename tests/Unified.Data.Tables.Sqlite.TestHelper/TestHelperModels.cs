using Unified.Data.Tables;

namespace Unified.Data.Tables.Sqlite.TestHelper;

/// <summary>The counter row both processes increment.</summary>
public sealed class HelperCounter : Entity
{
    public long Value { get; set; }

    public string? Note { get; set; }
}

/// <summary>One row of an all-or-nothing batch of the append loop.</summary>
public sealed class HelperBatchRow : Entity
{
    public int Batch { get; set; }

    public string? Payload { get; set; }
}
