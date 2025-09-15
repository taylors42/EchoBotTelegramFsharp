open System
open System.Threading
open System.Threading.Tasks
open Telegram.Bot
open Telegram.Bot.Types
open Telegram.Bot.Types.Enums
open Telegram.Bot.Types.ReplyMarkups
open echobot.Processor

let botToken = Environment.GetEnvironmentVariable "TELEGRAM_BOT_TOKEN"

let ProcessUpdate (bot: ITelegramBotClient) (update: Update) (ct: CancellationToken) : Task =
    task {
        match update.Type with
        | UpdateType.Message -> do! MessageProcessor bot update.Message 
        | _ -> ()
    }
let ProcessError (bot: ITelegramBotClient) (ex: Exception) (ct: CancellationToken) : Task =
    task {
        printfn $"{ex.Message}"
    }
    
[<EntryPoint>]
let main argv =
    use cts = new CancellationTokenSource()
    TelegramBotClient(botToken).StartReceiving(ProcessUpdate, ProcessError)
    printfn "Bot is running... press ENTER to quit."
    Task.Delay(-1, cts.Token).Wait()
    0