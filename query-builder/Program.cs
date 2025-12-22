using query_builder;
using query_builder.Enums;
using query_builder.RequestDTOs;

// Simple Query Example
var request = new QueryDto()
{
    Dml = Dml.SELECT,
    TableNames = new List<string> { "Employees" },
    Columns = new List<Column>
    {
        new Column { Name = ["Name", "Age"], TableName = "Employees" }
    },
    Condition = new Condition
    {
        ColumnName = "Age",
        ComparisonOperator = ComparisonOperators.GREATER_THAN,
        Value = 30
    }
};

Console.WriteLine("Generated Query (Normal query): ");
Console.WriteLine(QueryBuilderHelper.BuildQueryString(request));

// Inner Query Example
var request1 = new QueryDto()
{
    Dml = Dml.SELECT,
    TableNames = new List<string> { "Employees" },
    Columns = new List<Column>
    {
        new Column { Name = ["Name", "Age"], TableName = "Employees" }
    },

    Condition = new Condition
    {
        ColumnName = "Age",
        ComparisonOperator = ComparisonOperators.NONE,
        LogicalOperator = LogicalOperator.IN,
        InnerQuery = new QueryDto
        {
            Dml = Dml.SELECT,
            TableNames = new List<string> { "RetiredEmployees" },
            Columns = new List<Column>
            {
                new Column { Name = ["Age"], TableName = "RetiredEmployees" }
            }
        }
    }
};

Console.WriteLine("Generated Query (Inner Query): ");
Console.WriteLine(QueryBuilderHelper.BuildQueryString(request1));