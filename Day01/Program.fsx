open System.IO

let solve lines sorter =
    lines
    |> Seq.map (fun line -> int line)
    |> Seq.countBy id
    |> sorter (fun tuple -> snd tuple)
    |> Seq.take 3
    |> Seq.map fst
    |> Seq.reduce (*)

// let filename = "test.txt"
let filename = "input.txt"
let lines = File.ReadAllLines(filename)

printfn "Part 1: %d" (solve lines Seq.sortByDescending)
printfn "Part 2: %d" (solve lines Seq.sortBy)
