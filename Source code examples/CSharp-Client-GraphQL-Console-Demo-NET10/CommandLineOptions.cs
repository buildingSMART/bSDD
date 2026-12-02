using System.Text.Json;
using System.Text.Json.Nodes;

namespace ConsoleDemoGraphQL;

/// <summary>
/// Options given on the command line, see <see cref="GetUsage"/>.
/// </summary>
public class CommandLineOptions
{
    /// <summary>
    /// Use the machine to machine scenario (client credentials) instead of signing in as a user
    /// </summary>
    public bool MachineToMachine { get; private set; }

    /// <summary>
    /// Call the GraphQL endpoint without an access token (only public data)
    /// </summary>
    public bool Anonymous { get; private set; }

    /// <summary>
    /// Client id of your own app registration, only for the machine to machine scenario
    /// </summary>
    public string? ClientId { get; private set; }

    /// <summary>
    /// Secret of your own app registration, only for the machine to machine scenario
    /// </summary>
    public string? ClientSecret { get; private set; }

    /// <summary>
    /// Policy used for the client credentials flow
    /// </summary>
    public string Policy { get; private set; } = BsddSettings.PolicyClientCredentials;

    /// <summary>
    /// The GraphQL endpoint
    /// </summary>
    public string Url { get; private set; } = BsddSettings.GraphQlUrl;

    /// <summary>
    /// Uri of the dictionary to search in
    /// </summary>
    public string? DictionaryUri { get; private set; }

    /// <summary>
    /// Text to search for in the dictionary
    /// </summary>
    public string? SearchText { get; private set; }

    /// <summary>
    /// Uri of the class to show
    /// </summary>
    public string? ClassUri { get; private set; }

    /// <summary>
    /// Language code (e.g. "nl-NL") of the names and definitions
    /// </summary>
    public string? LanguageCode { get; private set; }

    /// <summary>
    /// File with your own GraphQL query
    /// </summary>
    public string? QueryFile { get; private set; }

    /// <summary>
    /// Variables (json object) for your own GraphQL query
    /// </summary>
    public JsonObject? Variables { get; private set; }

    /// <summary>
    /// Show the contents (claims) of the access token
    /// </summary>
    public bool ShowToken { get; private set; }

    public static bool TryParse(string[] args, out CommandLineOptions options, out string? error)
    {
        options = new CommandLineOptions();
        error = null;

        for (var i = 0; i < args.Length; i++)
        {
            var argument = args[i].ToLowerInvariant();
            string value;
            switch (argument)
            {
                case "--machine-to-machine":
                case "-m":
                    options.MachineToMachine = true;
                    break;
                case "--anonymous":
                case "-a":
                    options.Anonymous = true;
                    break;
                case "--client-id":
                    if (!TryGetValue(args, ref i, out value, out error)) return false;
                    options.ClientId = value;
                    break;
                case "--secret":
                    if (!TryGetValue(args, ref i, out value, out error)) return false;
                    options.ClientSecret = value;
                    break;
                case "--policy":
                    if (!TryGetValue(args, ref i, out value, out error)) return false;
                    options.Policy = value;
                    break;
                case "--url":
                case "-u":
                    if (!TryGetValue(args, ref i, out value, out error)) return false;
                    options.Url = value;
                    break;
                case "--dictionary":
                case "-d":
                    if (!TryGetValue(args, ref i, out value, out error)) return false;
                    options.DictionaryUri = value;
                    break;
                case "--search":
                case "-s":
                    if (!TryGetValue(args, ref i, out value, out error)) return false;
                    options.SearchText = value;
                    break;
                case "--class":
                case "-c":
                    if (!TryGetValue(args, ref i, out value, out error)) return false;
                    options.ClassUri = value;
                    break;
                case "--language":
                case "-l":
                    if (!TryGetValue(args, ref i, out value, out error)) return false;
                    options.LanguageCode = value;
                    break;
                case "--query-file":
                case "-q":
                    if (!TryGetValue(args, ref i, out value, out error)) return false;
                    options.QueryFile = value;
                    break;
                case "--variables":
                    if (!TryGetValue(args, ref i, out value, out error)) return false;
                    try
                    {
                        options.Variables = JsonNode.Parse(value) as JsonObject;
                    }
                    catch (JsonException exception)
                    {
                        error = $"--variables is not valid json: {exception.Message}";
                        return false;
                    }

                    if (options.Variables == null)
                    {
                        error = "--variables must be a json object, e.g. {\"uri\":\"...\"}";
                        return false;
                    }
                    break;
                case "--show-token":
                case "-t":
                    options.ShowToken = true;
                    break;
                case "--help":
                case "-h":
                case "-?":
                    error = null;
                    return false;
                default:
                    error = $"Unknown argument '{args[i]}'";
                    return false;
            }
        }

        if (options.Anonymous && options.MachineToMachine)
        {
            error = "Use either --anonymous or --machine-to-machine, not both";
            return false;
        }

        if (options.QueryFile != null && !File.Exists(options.QueryFile))
        {
            error = $"Query file '{options.QueryFile}' does not exist.";
            return false;
        }

        if (options.SearchText != null && options.DictionaryUri == null)
        {
            error = "--search needs the dictionary to search in: --dictionary <uri>";
            return false;
        }

        if (!options.MachineToMachine)
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(options.ClientId))
        {
            error = "The machine to machine scenario needs the client id of your app registration: --client-id <client id>";
            return false;
        }

        if (string.IsNullOrWhiteSpace(options.ClientSecret))
        {
            error = "The machine to machine scenario needs the secret of your app registration: --secret <secret>";
            return false;
        }

        return true;
    }

    public static string GetUsage()
    {
        return """
               bSDD GraphQL console demo

               Usage:
                 ConsoleDemoGraphQL [query options]                              Sign in as a user and run a query
                 ConsoleDemoGraphQL --machine-to-machine [m2m options] [query options]   Get a token for an application and run a query
                 ConsoleDemoGraphQL --anonymous --url <url> [query options]      Run a query without a token, needs an unsecured endpoint

               Query options (without any, the dictionaries are listed):
                 --dictionary <uri>          Dictionary to search in, use with --search
                 --search <text>             Search for classes in the dictionary
                 --class <uri>               Show a class with its properties
                 --language <code>           Language code (e.g. nl-NL) for --search and --class
                 --query-file <path>         Run your own GraphQL query from a file, e.g. Queries/countries.graphql
                 --variables <json>          Variables for your own query, e.g. {"uri":"https://..."}

               Options for all scenarios:
                 --url <url>                 GraphQL endpoint. Default: https://api.bsdd.buildingsmart.org/graphqls (secured)
                 --show-token                Show the claims in the access token (the token itself is not shown)

               Options for the machine to machine scenario:
                 --client-id <client id>     Client id of your app registration (required)
                 --secret <secret>           Secret of your app registration (required)
                 --policy <policy>           Policy for the client credentials flow. Default: B2C_1A_CLIENTCREDENTIALSFLOW

               Note: a secret on the command line can be read by other users of the machine and is stored in your
               command history. Use it for this demo only, in your own application use a certificate or a key vault.
               """;
    }

    private static bool TryGetValue(string[] args, ref int index, out string value, out string? error)
    {
        value = string.Empty;
        error = null;
        if (index + 1 >= args.Length)
        {
            error = $"Argument '{args[index]}' needs a value";
            return false;
        }

        index++;
        value = args[index];
        return true;
    }
}
