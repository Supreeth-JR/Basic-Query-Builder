using System.Collections.Immutable;
using query_builder.Enums;

namespace query_builder.Constants;

public static class Constants
{
    public static readonly ImmutableDictionary<ComparisonOperators, string> ComparisonOperatorsMappings = ImmutableDictionary.CreateRange(
        new KeyValuePair<ComparisonOperators, string>[]
        {
            KeyValuePair.Create(ComparisonOperators.EQUALS, "="),
            KeyValuePair.Create(ComparisonOperators.NOT_EQUALS, "!="),
            KeyValuePair.Create(ComparisonOperators.GREATER_THAN, ">"),
            KeyValuePair.Create(ComparisonOperators.GREATER_THAN_OR_EQUALS, ">="),
            KeyValuePair.Create(ComparisonOperators.LESS_THAN_OR_EQUALS, "<=" )
        });

    public static readonly ImmutableDictionary<LogicalOperator, string> LogicalOperatorsMappings = ImmutableDictionary.CreateRange(
        new KeyValuePair<LogicalOperator, string>[]
        {
            KeyValuePair.Create(LogicalOperator.LIKE, "LIKE" ),
            KeyValuePair.Create(LogicalOperator.IN, "IN" ),
            KeyValuePair.Create(LogicalOperator.NOT_IN, "NOT IN" ),
            KeyValuePair.Create(LogicalOperator.EXISTS, "EXISTS" )
        });
}
