open System.IO

let colors = Map [ 'r', 0; 'o', 1; 'y', 2; 'g', 3; 'b', 4; 'v', 5 ]

let rec solve program current total =
    match program with
    | [] -> total
    | head :: tail ->
        let offset = if head < current then head + 6 else head
        let jump = if offset = current then 6 else offset - current
        solve tail head (total + jump)

// let filename= "test.txt"
let filename = "input.txt"

let program =
    File.ReadAllText(filename) |> Seq.map (fun c -> colors[c]) |> Seq.toList

printfn "Part 1: %d" (solve program 0 0)

let arranged = program |> List.sortByDescending (fun c -> if c = 0 then 6 else c)

printfn "Part 2: %d" (solve arranged 0 0)
