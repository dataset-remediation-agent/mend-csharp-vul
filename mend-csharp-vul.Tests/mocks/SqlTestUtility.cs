using System.Data;
using System.Text.RegularExpressions;

public static class SqlTestUtility
{
    public static bool IsQueryValid(string expectedQuery, IDbCommand command)
    {
        // Normalize queries by removing extra white spaces for direct string comparison
        string normalizedExpectedQuery = NormalizeQuery(expectedQuery);
        string normalizedActualQuery = NormalizeQuery(command.CommandText);

        if (command.Parameters.Count > 0)
        {
            foreach (IDbDataParameter parameter in command.Parameters)
            {
                // Replace parameter placeholders in the expected query with actual values for comparison
                // This assumes parameters in the query are named as @ParamName
                // Adjust the replacement logic based on your parameter naming conventions and SQL dialect
                string parameterPlaceholder = parameter.ParameterName.StartsWith("@") ? parameter.ParameterName : "@" + parameter.ParameterName;
                string parameterValue = parameter.Value.ToString();
                // For simplicity, wrapping the value in quotes. Adapt this based on actual data types and SQL dialect
                normalizedActualQuery = normalizedActualQuery.Replace(parameterPlaceholder, $"'{parameterValue}'");
            }
        }

        return normalizedExpectedQuery == normalizedActualQuery;
    }

    private static string NormalizeQuery(string query)
    {
        // Remove multiple spaces, new lines and tabs, then trim
        return Regex.Replace(query, @"\s+", " ").Trim();
    }
}
