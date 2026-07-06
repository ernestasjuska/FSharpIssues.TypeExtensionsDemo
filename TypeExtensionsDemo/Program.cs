using System.Reflection;
using System.Runtime.CompilerServices;
using ThingsLibrary;
using static ThingExtensionsFix;
using static ThingsLibrary.ThingExtensions.ThingExtensionMethods;

foreach (var member in typeof(ThingExtensions).GetMembers())
{
    Console.WriteLine($"{member.MemberType} {member.Name}");
}
Console.WriteLine();

//ThingsLibrary.ThingExtensionMethods2.

foreach (var thing in Thing.Values)
{
    Console.WriteLine($"Thing: {thing}");
    Console.WriteLine($"  Color: {thing.Color}");
    //Console.WriteLine($"  Texture: {thing.Texture}"); // member Texture does not exist
    Console.WriteLine($"  TextureFix: {thing.TextureFix}");
    Console.WriteLine($"  TextureExtension: {thing.GetTexture()}");
}
Console.WriteLine();

Console.WriteLine("Done.");

// Workaround #1: manually coding extension methods class on C# side

public static class ThingExtensionsFix
{
    //private static readonly MethodInfo _getThingTextureMethodInfo =
    //    typeof(ThingExtensions).GetMethods().First(x => x.Name == "Thing.get_Texture");

    //extension(Thing @this)
    //{
    //    public string TextureFix => (string)_getThingTextureMethodInfo.Invoke(null, [@this])!;
    //}
}

//public static class ThingExtensionsFix
//{
//    [SpecialName]
//    public sealed class xCB1060B9B8E6E0CF4796D8D9F652B67F
//    {
//        [SpecialName]
//        public static class x9E407C5424B735E28A38DE95816358BC
//        {
//        }
//    }


//#pragma warning disable CS8335
//    [ExtensionMarker("<M>$9E407C5424B735E28A38DE95816358BC")]
//    public string TextureFix
//    {
//        [ExtensionMarker("<M>$9E407C5424B735E28A38DE95816358BC")]
//        get
//        {
//            throw new NotSupportedException();
//        }
//    }
//#pragma warning restore CS8335

//        private static readonly MethodInfo _getThingTextureMethodInfo = typeof(ThingExtensions).GetMethods().First((MethodInfo x) => x.Name == "Thing.get_Texture");

//    public static string get_TextureFix(Thing @this)
//    {
//        return (string)_getThingTextureMethodInfo.Invoke(null, [@this])!;
//    }
//}