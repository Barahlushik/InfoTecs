namespace InfoTecs.Models.dto;

public class ResultDto
{
    public string FileName { get; set; } = default!;

    public DateTime MinDate { get; set; }

    public double DeltaSeconds { get; set; }

    public double AvgExecutionTime { get; set; }

    public double AvgValue { get; set; }

    public double MedianValue { get; set; }

    public double MinValue { get; set; }

    public double MaxValue { get; set; }

    public int RowsCount { get; set; }
}