namespace ThingsLibrary

module ThingExtensions =
    type Thing with
        member this.Texture =
            match this with
            | A -> "smooth"
            | B -> "rough"
            | C -> "smooth"

    // Workaround #2: manually coding extension methods class on F# side

    open System.Runtime.CompilerServices

    [<Extension>]
    type ThingExtensionMethods =
        [<Extension>]
        static member GetTexture(x: Thing): string = x.Texture
