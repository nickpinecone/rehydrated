using System.IO;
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
    public static class Terraria
    {
        public static class Images
        {
            public static string MagicPixel => "Terraria/Images/MagicPixel";
        }
    }
}