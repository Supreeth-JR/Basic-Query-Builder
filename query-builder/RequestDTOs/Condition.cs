using query_builder.Enums;

namespace query_builder.RequestDTOs;

public class Condition
{
    public string ColumnName { get; set; }
    public ComparisonOperators ComparisonOperator { get; set; }
    public LogicalOperator LogicalOperator { get; set; }
    public object Value { get; set; }
    public QueryDto InnerQuery { get; set; }
    public Condition NextCondition { get; set; }
}
