using System.Text;
using query_builder.Enums;
using query_builder.RequestDTOs;

namespace query_builder;

public static class QueryBuilderHelper
{
    internal static string BuildQueryString(QueryDto request)
    {
        StringBuilder query = new StringBuilder();
        query.Append(request.Dml.ToString()).Append(" ");
        query.Append(string.Join(", ", request.Columns.ConvertAll(c => string.Join(", ", c.Name)))).Append(" ");
        query.Append("FROM ").Append(string.Join(", ", request.TableNames)).Append(" ");

        if (request.Condition is not null)
        {
            query.Append("WHERE ")
                 .Append(request.Condition.ColumnName).Append(" ");

            if (request.Condition.ComparisonOperator == ComparisonOperators.NONE &&
                (request.Condition.LogicalOperator == LogicalOperator.IN || request.Condition.LogicalOperator == LogicalOperator.NOT_IN))
            {
                query.Append(GetOperator(request.Condition.LogicalOperator)).Append(" ")
                     .Append("(")
                     .Append(BuildQueryString(request.Condition.InnerQuery))
                     .Append(")");
            }
            else
            {
                query.Append(GetOperator(request.Condition.ComparisonOperator)).Append(" ")
                     .Append(request.Condition.Value);

            }
        }
        return query.ToString();
    }


    private static string GetOperator(ComparisonOperators operators)
    {
        return Constants.Constants.ComparisonOperatorsMappings.TryGetValue(operators, out var op)
        ? op
        : throw new ArgumentException("Invalid ComparisonOperator");
    }

    private static string GetOperator(LogicalOperator operators)
    {
        return Constants.Constants.LogicalOperatorsMappings.TryGetValue(operators, out var op)
        ? op
        : throw new ArgumentException("Invalid LogicalOperator");
    }
}
