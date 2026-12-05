namespace WebTimViec.Services;

public static class ImageUpload
{
    public static async Task<string?> GetExtensionAsync(IFormFile file)
    {
        if (file.Length < 8 || file.Length > 2 * 1024 * 1024)
        {
            return null;
        }

        await using var stream = file.OpenReadStream();
        byte[] header = new byte[(int)Math.Min(file.Length, 16)];
        await stream.ReadExactlyAsync(header);
        if (header.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }))
        {
            return ".png";
        }

        if (header[0] == 255 && header[1] == 216 && header[2] == 255)
        {
            return ".jpg";
        }

        if (header.Length == 16 && header.AsSpan(0, 4).SequenceEqual("RIFF"u8) &&
            header.AsSpan(8, 7).SequenceEqual("WEBPVP8"u8) &&
            header[15] is (byte)' ' or (byte)'L' or (byte)'X')
        {
            return ".webp";
        }

        return null;
    }
}
