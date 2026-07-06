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

open ThingExtensions
open System.Runtime.CompilerServices

module ThingExtensionMethods2 =
    let get_TextureFix(this: Thing) = this.Texture

    [<SpecialName>]
    [<Sealed>]
    [<CompiledName("<G>$CB1060B9B8E6E0CF4796D8D9F652B67F")>]
    type C1() =
        [<ExtensionMarker("<M>$9E407C5424B735E28A38DE95816358BC")>]
        [<CompiledName("get_TextureFix")>]
        member _.TextureFix
            with [<ExtensionMarker("<M>$9E407C5424B735E28A38DE95816358BC")>] get() = ""

        [<SpecialName>]
        [<Sealed>]
        [<CompiledName("<M>$9E407C5424B735E28A38DE95816358BC")>]
        type C2() = class end      
        
