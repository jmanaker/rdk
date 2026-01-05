// For more information see https://aka.ms/fsharp-console-apps
open System
open System.Net.Http
open System.Threading.Tasks
open System.Text.Json

//JSON formatting.  See https://openweathermap.org/api/one-call-3
[<CLIMutable>]
type City = {
    name: string;
    local_names:Map<string,string>;
    lat: float;
    lon: float;
    country: string;
    state: string option;
}

[<CLIMutable>]
type WeatherResponse = {
    lat: float;
    lon: float;
    tz: string;
    date: string;
    units: string;
    weather_overview: string;
}

//[<CLIMutable>]
//type WeatherDescription = {
//    id: int;
//    main: string;
//    description: string;
//    icon: string;
//}

//[<CLIMutable>]
//type CurrentWeather = {
//    dt: int;
//        sunrise: int option;
//        sunset: int option;
//        temp: float option;
//        feels_like: float option;
//        pressure: int option;
//        humidity: int option;
//        dew_point: float option;
//        clouds: int option;
//        uvi: float option;
//        visibility: int option;
//        wind_speed: float option;
//        wind_gust: float option;
//        wind_deg: int option;
//        rain: float option;
//        snow: float option;
//        weather: WeatherDescription;
//}

//[<CLIMutable>]
//type alerts = {
//    sender_name: string;
//    event: string;
//    start: int;
//    ``end``: int;
//    description: string;
//    tags: string[];
//}

//[<CLIMutable>]
//type WeatherResponse = {
//    lat: float;
//    lon: float;
//    timezone: string;
//    timezone_offset: int;
//    current: CurrentWeather;
//}

//Utility module for web requests  
module Web =
    // Reuse HttpClient instance for performance
    let private httpClient = new HttpClient(Timeout = TimeSpan.FromSeconds(40.0))

    let getStringAsync (url: string) : Async<Result<string, string>> =
        async {
            try
                let! response = httpClient.GetAsync url |> Async.AwaitTask
                let! body = response.Content.ReadAsStringAsync() |> Async.AwaitTask

                if response.IsSuccessStatusCode then
                    return Ok body
                else
                    return Error (sprintf "HTTP Error: %A - %s" response.StatusCode body)
            with
            | :? TaskCanceledException -> return Error "Request timed out"
            | ex -> return Error (sprintf "Network issue: %s" ex.Message)
        }

let api_key = "fa38a47fe815a0e530b66677445750ff"
let geocode query key = $"http://api.openweathermap.org/geo/1.0/direct?q={query}&limit=1&appid={key}"
let weather lat lon key = ("https://api.openweathermap.org/data/3.0/onecall/overview?" + 
    $"lat={lat}&lon={lon}&appid={key}")

let sendQry<'T> q = 
    match Web.getStringAsync q |> Async.RunSynchronously with
    | Ok body -> JsonSerializer.Deserialize<'T>(body)
    | Error msg -> raise (Exception msg)

let qryWeather(loc:City) = 
    let weather = weather loc.lat loc.lon api_key |> sendQry<WeatherResponse>
    printfn($"The current weather in {loc.name} is:\n{weather.weather_overview}")

let input (prompt: string) =
    printfn "%s" prompt
    Console.ReadLine()


try
    let mutable favorites=new System.Collections.Generic.List<City>()
    let mutable city = ""
    while city.ToLower() <> "exit" do 
        city <- input("Enter city name (or 'fav' to display favorites, or 'exit' to quit): ")
        match city.ToLower() with
        | "fav" -> 
            printfn("Favorite cities:")
            Seq.mapi (fun index element -> printfn($"({index}) {element.name}")) favorites
            |> Seq.toList |> ignore
            let index = input("Enter index: ") |> int
            let task = input("'remove' or 'display'?")
            match task.ToLower() with
            | "remove" -> favorites.RemoveAt(index)
            | "display" -> 
                qryWeather favorites[index]
            | _ -> printfn("Invalid option.")
        | "exit" -> ()
        | _ ->
            let loc = (geocode city api_key |> sendQry<City[]>)[0]
            printfn($"Interpreting as: {loc.name} ({loc.lat}, {loc.lon})")
            let fn = 
                if favorites.Count = 3 then 
                    qryWeather 
                else 
                    match input("Options: (1) display weather (2) add to favorites") with
                    | "1" -> qryWeather
                    | "2" -> favorites.Add
            fn loc
with
| ex -> reraise() //printfn($"An error occurred: {ex.Message}")