namespace InfoTecs.Models;

public class ValueEntity
{
    public long Id { get; set; }

    public Guid ResultId { get; set; }
    public ResultEntity Result { get; set; } = default!;

    public DateTime Date { get; set; }

    public double ExecutionTime { get; set; }
    public double Value { get; set; }
}