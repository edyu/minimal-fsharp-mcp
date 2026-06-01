module monkey

open Microsoft.Extensions.Hosting
open Microsoft.Extensions.Logging
open ModelContextProtocol.Server
open System
open System.Net.Http
open System.Net.Http.Json
open System.ComponentModel
open System.Text.Json

type Monkey = { Name: string option; Location: string option; Details: string option; Image: string option; Population: int; Latitude: double; Longitude: double }

type MonkeyService = private { client: HttpClient; mutable monkeys: Monkey list } with
    static member Create () =
        { client = new HttpClient(); monkeys = [] }

    member this.GetMonkeys () =
        if this.monkeys.IsEmpty then
            let url = "https://montemagno.com/monkeys.json"
            task {
                let! monkeys = this.client.GetFromJsonAsync<Monkey list> url
                this.monkeys <- monkeys
            } |> Async.AwaitTask |> Async.RunSynchronously
        this.monkeys

    member this.GetMonkey(name: string) =
        let monkey = this.GetMonkeys() |> List.tryFind (fun x -> match x.Name with
                                                                    | Some n -> n = name
                                                                    | None -> false)
        match monkey with
        | Some m -> m
        | None -> this.monkeys.Head

[<McpServerToolType>]
type MonkeyTool =
    [<McpServerTool;
    Description "Get a list of monkeys.">]
    static member GetMonkeys (monkeyService: MonkeyService) =
        let monkeys = monkeyService.GetMonkeys()
        JsonSerializer.Serialize monkeys

    [<McpServerTool;
    Description "Get a monkey by name.">]
    static member GetMonkey (monkeyService: MonkeyService, name: string) =
        let monkey = monkeyService.GetMonkey name
        JsonSerializer.Serialize monkey
