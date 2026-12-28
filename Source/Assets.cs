using System.IO;
using Microsoft.Xna.Framework;
using TypedPath;

namespace Rehydrated;

[TypedPath("Assets", originalFilename: true)]
public partial class Assets : ITypedPath
{
    private static string Wrap(string path) =>
        $"Rehydrated/{Path.GetDirectoryName(path)}/{Path.GetFileNameWithoutExtension(path)}";
}

public partial class Assets
{
    public static class Colors
    {
        public static readonly Color WaterColor = new(81, 151, 237);
    }

    public static class Terraria
    {
        public static class Images
        {
            public const string MagicPixel = "Terraria/Images/MagicPixel";
        }
    }
}
