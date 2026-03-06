using System.IO;

public class DirectoryUtilities
{
    public static void CopyDirectory(string sourceDir, string destinationDir)
    {
        Directory.CreateDirectory(destinationDir);

        foreach (string filePath in Directory.GetFiles(sourceDir))
        {
            if (Path.GetExtension(filePath).Equals(".meta", System.StringComparison.OrdinalIgnoreCase))
                continue;

            string fileName = Path.GetFileName(filePath);
            string destFile = Path.Combine(destinationDir, fileName);
            File.Copy(filePath, destFile, true);
        }

        foreach (string subDir in Directory.GetDirectories(sourceDir))
        {
            string dirName = Path.GetFileName(subDir);
            string destSubDir = Path.Combine(destinationDir, dirName);
            CopyDirectory(subDir, destSubDir);
        }
    }
}