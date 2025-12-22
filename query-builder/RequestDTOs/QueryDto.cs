using query_builder.Enums;

namespace query_builder.RequestDTOs;

public class QueryDto
{
    public Dml Dml { get; set; }
    public List<string> TableNames { get; set; }
    public List<Column> Columns { get; set; }
    public Condition Condition { get; set; }
    public Dictionary<Condition, LogicalOperator> Conditions { get; set; }
}
