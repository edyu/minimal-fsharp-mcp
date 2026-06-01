module Echo

open Microsoft.Extensions.DependencyInjection
open Microsoft.Extensions.Hosting
open Microsoft.Extensions.Logging
open ModelContextProtocol.Server
open System
open System.ComponentModel

[<McpServerToolType>]
type EchoTool =
    [<McpServerTool;
    Description "Echoes the message back to the client.">]
    static member Echo (message: string) = $"Hello from F#: {message}"
    static member ReverseEcho (message: string) = message |> Seq.rev |> Seq.toArray |> String
