// Задание 1: Вариант - 9
open System;

[<EntryPoint>]
let main args = 
    let list_1 = ["I"; "II"; "III"; "IV"; "V"; "VI"; "VII"; "VIII"; "IX"] 
    printfn "Исходный список: %A" list_1
    let list_2 = List.map (fun i -> match i with
                                    | "I" -> 1
                                    | "II" -> 2
                                    | "III" -> 3
                                    | "IV" -> 4
                                    | "V" -> 5
                                    | "VI" -> 6
                                    | "VII" -> 7
                                    | "VIII" -> 8
                                    | "IX" -> 9
                                    | " " -> 0) list_1
    let sum = List.fold (fun acc (sum) -> acc + sum) 0 list_2
    printfn "Сумма элементов списка = %i" sum
    0