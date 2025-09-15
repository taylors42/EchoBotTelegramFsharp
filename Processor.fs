namespace echobot
open Context
open System.Threading.Tasks
open Telegram.Bot
open Telegram.Bot.Types

module Processor =
    let CommandProcessor (bot: ITelegramBotClient) (message: Message) =
        task {
            let chatId = message.Chat.Id
            do! bot.SendMessage(chatId, "At this moment I don't recognize commands")
                |> Async.AwaitTask
                |> Async.StartAsTask
                :> Task
        }
    let MessageProcessor (bot: ITelegramBotClient) (message: Message) =
        task {
            let chatId = message.Chat.Id
            let text = message.Text
            let username = message.Chat.FirstName
            if (text.StartsWith "/") then
                do! CommandProcessor bot message
            else 
                match (userExists chatId) with
                | true -> ()
                | false ->
                    addUser chatId
                    let msg = "Welcome, this is your first message with me"
                    do! bot.SendMessage(chatId, msg)
                        |> Async.AwaitTask
                        |> Async.StartAsTask
                        :> Task
                        
                let msgTxt = $"{username} : {text}"
                do! bot.SendMessage(chatId, msgTxt)
                        |> Async.AwaitTask
                        |> Async.StartAsTask
                        :> Task
        }