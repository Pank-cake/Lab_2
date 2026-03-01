// Задание 1: Вариант - 9
open System;

// Проверка числа на корректность
let rec Check_quantity() =
    let input = Console.ReadLine()
    let succes, n = Int32.TryParse(input)
    if succes then
       n
    else
        printfn "Ошибка: Введенное число должно быть целым. Введите другое число: "
        Check_quantity()

// Создание исходного списка
let Create_List quantity =
    [
        for i in 1..quantity do
            printfn "Введите число %i: " i
            let number = Check_quantity()
            yield number 
    ]

[<EntryPoint>]
let main args = 
    printfn "Введите количество чисел, входящих в исходный список: "
    let quantity = Check_quantity()
    let list_1 = Create_List quantity
    printfn "Исходный список: %A" list_1
    let list_2 = List.map (fun i -> if i%2 = 0 then 
                                       true
                                    else false) list_1
    printf "Новый список: %A" list_2
    0