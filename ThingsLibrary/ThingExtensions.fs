namespace ThingsLibrary

module ThingExtensions =
    type Thing with
        member this.Texture =
            match this with
            | A -> "smooth"
            | B -> "rough"
            | C -> "smooth"
