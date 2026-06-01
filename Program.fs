module Main

open Microsoft.Extensions.DependencyInjection
open Microsoft.Extensions.Hosting
open Microsoft.Extensions.Logging
open ModelContextProtocol.Server
open System
open System.ComponentModel

[<EntryPoint>]
let main args =
    let builder = Host.CreateApplicationBuilder args

    builder.Logging.AddConsole(fun consoleLogOptions ->
        // Configure all logs to go to stderr
        consoleLogOptions.LogToStandardErrorThreshold <- LogLevel.Trace
    ) |> ignore

    builder.Services
        .AddMcpServer()
        .WithStdioServerTransport()
        .WithToolsFromAssembly() |> ignore
    
    builder.Build().RunAsync() |> System.Threading.Tasks.Task.WaitAny |> ignore

    0
