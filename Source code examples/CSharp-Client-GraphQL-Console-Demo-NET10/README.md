# bSDD C# GraphQL console demo

Shows how to query the bSDD via GraphQL with .NET 10, signed in as a user, as an application (machine to machine)
or anonymously.

GraphQL endpoint: `https://api.bsdd.buildingsmart.org/graphqls`. It is secured, so every request needs an access token.
Use `--url` to call another endpoint, e.g. `https://test.bsdd.buildingsmart.org/graphqls`.

The authentication is the same as in the [.NET 10 console demo](../CSharp-Client-Console-Demo-NET10/README.md):

| Scenario | Who authenticates | See |
| --- | --- | --- |
| User (default) | A person signs in interactively | `UserAuthentication.cs` |
| Machine to machine | Your app registration, with client id and secret | `ApplicationAuthentication.cs` |
| Anonymous | Nobody, only public data. The secured endpoint answers `401`, use `--url` with an unsecured endpoint | |

## Examples

List all dictionaries (includes the private dictionaries you have access to):

```
ConsoleDemoGraphQL
```

Search for classes in a dictionary:

```
ConsoleDemoGraphQL --dictionary https://identifier.buildingsmart.org/uri/buildingsmart/ifc/4.3 --search wall
```

Show a class with its properties:

```
ConsoleDemoGraphQL --class https://identifier.buildingsmart.org/uri/buildingsmart/ifc/4.3/class/IfcWall
```

Run your own query, with variables:

```
ConsoleDemoGraphQL --query-file Queries/dictionary-classes.graphql --variables "{\"uri\":\"https://identifier.buildingsmart.org/uri/buildingsmart/ifc/4.3\",\"searchText\":\"door\"}"
```

As an application instead of a user:

```
ConsoleDemoGraphQL --machine-to-machine --client-id <client id> --secret <secret> --class <class uri>
```

## How a GraphQL request works

A GraphQL request is an HTTP `POST` with a json body `{"query": "...", "variables": {...}}` and the access token in the
`Authorization: Bearer` header. See `BsddGraphQlClient.cs`.

- GraphQL returns errors in the `errors` array of the response, the demo reports them and exits with code 1.
- Some arguments, like `languageCode` of `classSearch`, are non-null with a default value. Leave a variable out of
  `variables` to use the default, sending `null` gives an error.
- A `404` means the endpoint is not found: check the url, or the API management configuration.
- A `401` means the access token is missing or invalid: the secured endpoint `/graphqls` does not accept anonymous calls.

## All command line options

Query options (without any, the dictionaries are listed):

| Option | Description |
| --- | --- |
| `--dictionary <uri>`, `-d <uri>` | Dictionary to search in, use with `--search` |
| `--search <text>`, `-s <text>` | Search for classes in the dictionary |
| `--class <uri>`, `-c <uri>` | Show a class with its properties |
| `--language <code>`, `-l <code>` | Language code (e.g. `nl-NL`) for `--search` and `--class` |
| `--query-file <path>`, `-q <path>` | Run your own GraphQL query from a file, see the `Queries` folder |
| `--variables <json>` | Variables for your own query |

Options for all scenarios:

| Option | Description |
| --- | --- |
| `--url <url>`, `-u <url>` | GraphQL endpoint. Default: `https://api.bsdd.buildingsmart.org/graphqls` (secured) |
| `--anonymous`, `-a` | Do not sign in, only public data is returned. Needs an unsecured endpoint, see `--url` |
| `--show-token`, `-t` | Show the claims in the access token (the token itself is not shown) |
| `--help`, `-h`, `-?` | Show usage |

Options for the machine to machine scenario:

| Option | Description |
| --- | --- |
| `--machine-to-machine`, `-m` | Authenticate as application |
| `--client-id <client id>` | Client id of your app registration (required) |
| `--secret <secret>` | Secret of your app registration (required) |
| `--policy <policy>` | Policy for the client credentials flow. Default: `B2C_1A_CLIENTCREDENTIALSFLOW` |

> A secret on the command line can be read by other users of the machine and ends up in your command history.
> That is fine for this demo; in your own application use a certificate or a key vault.
> `Properties/launchsettings.json` is in `.gitignore`, so a secret you put there is not committed.
