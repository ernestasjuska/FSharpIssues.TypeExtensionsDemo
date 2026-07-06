namespace ThingsLibrary

type Thing =
    | A
    | B
    | C
      
type Thing with
    static member Values = [A; B; C]

    member this.Color =
        match this with
        | A -> "red"
        | B -> "green"
        | C -> "blue"
