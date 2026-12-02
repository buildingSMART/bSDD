using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace ConsoleDemoGraphQL;

/// <summary>
/// Calls the bSDD GraphQL endpoint. A GraphQL request is a POST with a json body containing the query and its variables.
/// </summary>
/// <remarks>
/// GraphQL returns HTTP 200 also when the query has errors, the errors are in the "errors" array of the response.
/// You can explore the schema in the GraphQL playground (Banana Cake Pop) by opening the endpoint in a browser.
/// </remarks>
public class BsddGraphQlClient(string graphQlUrl, string? accessToken)
{
    private static readonly JsonSerializerOptions FormatOptions = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly HttpClient httpClient = new();

    /// <summary>
    /// All dictionaries. If you are signed in, it includes the private dictionaries you have access to.
    /// </summary>
    public const string DictionariesQuery = """
        query {
          dictionaries {
            name
            version
            uri
            status
            languageCode
          }
        }
        """;

    /// <summary>
    /// Search for classes in a dictionary.
    /// The arguments of classSearch are non-null with default "", so the variables get the same default.
    /// </summary>
    public const string ClassSearchQuery = """
        query ($dictionaryUri: String!, $searchText: String! = "", $languageCode: String! = "") {
          dictionary(uri: $dictionaryUri) {
            name
            version
            classSearch(searchText: $searchText, languageCode: $languageCode) {
              code
              name
              uri
            }
          }
        }
        """;

    /// <summary>
    /// A class with its properties
    /// </summary>
    public const string ClassQuery = """
        query ($classUri: String!, $languageCode: String) {
          class(uri: $classUri, languageCode: $languageCode) {
            code
            name
            definition
            classType
            relatedIfcEntityNames
            properties {
              code
              name
              propertySet
              dataType
              uri
            }
          }
        }
        """;

    /// <summary>
    /// Sends the query and prints the response
    /// </summary>
    /// <returns>True if the request succeeded and the response has no errors</returns>
    public async Task<bool> ExecuteAsync(string query, JsonObject? variables = null, CancellationToken cancellationToken = default)
    {
        var body = new JsonObject
        {
            ["query"] = query,
            ["variables"] = variables
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, graphQlUrl) { Content = JsonContent.Create(body) };
        if (!string.IsNullOrEmpty(accessToken))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        }

        using var response = await httpClient.SendAsync(request, cancellationToken);
        var responseText = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine($"GraphQL request to '{graphQlUrl}' failed: {(int)response.StatusCode} {response.ReasonPhrase}");
            switch (response.StatusCode)
            {
                case HttpStatusCode.NotFound:
                    Console.WriteLine("The GraphQL endpoint is not found. Check the url, or the API management configuration of this endpoint.");
                    break;
                case HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden:
                    Console.WriteLine("The access token is missing, invalid or does not grant access to this endpoint.");
                    break;
            }

            Console.WriteLine(responseText);
            return false;
        }

        JsonNode? responseJson;
        try
        {
            responseJson = JsonNode.Parse(responseText);
        }
        catch (JsonException)
        {
            Console.WriteLine("The response is not json:");
            Console.WriteLine(responseText);
            return false;
        }

        Console.WriteLine(responseJson?.ToJsonString(FormatOptions));

        if (responseJson?["errors"] is JsonArray { Count: > 0 } errors)
        {
            Console.WriteLine($"The response contains {errors.Count} error(s).");
            return false;
        }

        return true;
    }
}
