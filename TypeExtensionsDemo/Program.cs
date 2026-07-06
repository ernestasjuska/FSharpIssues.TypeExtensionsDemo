using System.Reflection;
using ThingsLibrary;
using static ThingExtensionsFix;
using static ThingsLibrary.ThingExtensions.ThingExtensionMethods;

foreach (var member in typeof(ThingExtensions).GetMembers())
{
    Console.WriteLine($"{member.MemberType} {member.Name}");
}
Console.WriteLine();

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
    private static readonly MethodInfo _getThingTextureMethodInfo =
        typeof(ThingExtensions).GetMethods().First(x => x.Name == "Thing.get_Texture");

    extension(Thing @this)
    {
        public string TextureFix => (string)_getThingTextureMethodInfo.Invoke(null, [@this])!;
    }
}
