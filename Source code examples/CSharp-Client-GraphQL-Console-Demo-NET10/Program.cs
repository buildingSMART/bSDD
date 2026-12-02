using System.Text.Json.Nodes;
using ConsoleDemoGraphQL;

// Demo of querying the bSDD via GraphQL, with the two ways to authenticate:
// - as a user: the user signs in and the API uses the e-mail address in the token (see UserAuthentication)
// - as an application (machine to machine): the app registration signs in with its secret (see ApplicationAuthentication)
// Run with --help to see all options.

if (!CommandLineOptions.TryParse(args, out var options, out var error))
{
    if (error != null)
    {
        Console.WriteLine(error);
        Console.WriteLine();
    }

    Console.WriteLine(CommandLineOptions.GetUsage());
    return error == null ? 0 : 1;
}

try
{
    var accessToken = await GetAccessTokenAsync(options);
    if (accessToken != null && options.ShowToken)
    {
        TokenDisplay.Show(accessToken);
    }

    var (query, variables) = GetQuery(options);

    Console.WriteLine($"Calling '{options.Url}'...");
    var client = new BsddGraphQlClient(options.Url, accessToken);
    var isOk = await client.ExecuteAsync(query, variables);
    return isOk ? 0 : 1;
}
catch (Exception exception)
{
    Console.WriteLine(exception.Message);
    return 1;
}

// Gets an access token for the user or the application, or none for anonymous access
static async Task<string?> GetAccessTokenAsync(CommandLineOptions options)
{
    if (options.Anonymous)
    {
        Console.WriteLine("Anonymous: no access token, only public data is returned.");
        return null;
    }

    if (options.MachineToMachine)
    {
        Console.WriteLine($"Getting an access token for application '{options.ClientId}'...");
        return await new ApplicationAuthentication(options.ClientId!, options.ClientSecret!, options.Policy).GetAccessTokenAsync();
    }

    Console.WriteLine("Signing in as user...");
    var accessToken = await new UserAuthentication().GetAccessTokenAsync();
    if (string.IsNullOrEmpty(accessToken))
    {
        throw new InvalidOperationException("No access token");
    }

    return accessToken;
}

// Picks the query to run from the options
static (string Query, JsonObject? Variables) GetQuery(CommandLineOptions options)
{
    if (options.QueryFile != null)
    {
        Console.WriteLine($"Query: from file '{options.QueryFile}'");
        return (File.ReadAllText(options.QueryFile), options.Variables);
    }

    if (options.ClassUri != null)
    {
        Console.WriteLine($"Query: class '{options.ClassUri}'");
        return (BsddGraphQlClient.ClassQuery, WithoutNulls(new JsonObject
        {
            ["classUri"] = options.ClassUri,
            ["languageCode"] = options.LanguageCode
        }));
    }

    if (options.DictionaryUri != null)
    {
        Console.WriteLine($"Query: search '{options.SearchText}' in dictionary '{options.DictionaryUri}'");
        return (BsddGraphQlClient.ClassSearchQuery, WithoutNulls(new JsonObject
        {
            ["dictionaryUri"] = options.DictionaryUri,
            ["searchText"] = options.SearchText,
            ["languageCode"] = options.LanguageCode
        }));
    }

    Console.WriteLine("Query: all dictionaries");
    return (BsddGraphQlClient.DictionariesQuery, null);
}

// Leaves out variables that are not given, so the default value in the query is used.
// Sending null for a non-null variable is an error, even if the variable has a default value.
static JsonObject WithoutNulls(JsonObject variables)
{
    foreach (var name in variables.Where(variable => variable.Value == null).Select(variable => variable.Key).ToList())
    {
        variables.Remove(name);
    }

    return variables;
}
