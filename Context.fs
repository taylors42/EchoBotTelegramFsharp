namespace echobot
open System
open System.Collections.Generic
module Context = 
    let usersList = ResizeArray<int64>()

    let userExists user = usersList.Contains user 

    let addUser user = 
        match (userExists user) with
        | true -> ()
        | false -> usersList.Add user