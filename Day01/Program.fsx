open System.IO

let solve lines sorter =
    lines
    |> Seq.map int
    |> Seq.countBy id
    |> sorter snd
    |> Seq.take 3
    |> Seq.map fst
    |> Seq.reduce (*)

// let filename = "test.txt"
let filename = "input.txt"
let lines = File.ReadAllLines(filename)

printfn "Part 1: %d" (solve lines Seq.sortByDescending)
printfn "Part 2: %d" (solve lines Seq.sortBy)
