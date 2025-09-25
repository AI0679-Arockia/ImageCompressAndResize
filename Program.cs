using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

class Program
{
   
     static void ProcessImage(string sourcePath, string destinationPath)
    {
        using (var fs = new FileStream(sourcePath, FileMode.Open, FileAccess.Read))
        using (var image = Image.FromStream(fs))
        {
            // If the image is exactly 1280x720 → resize 40%
            if (image.Width > 1275 && image.Height > 715)
            {
                int newWidth = (int)(image.Width * 0.4);
                int newHeight = (int)(image.Height * 0.4);

               using (var resized = new Bitmap(image, new Size(newWidth, newHeight)))
                            {
                                var encoder = GetEncoder(ImageFormat.Jpeg);
                                var encoderParams = new EncoderParameters(1);
                                encoderParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 85L); // adjust quality

                                resized.Save(destinationPath, encoder, encoderParams);
                            }
            }
            else
            {
                // Just compress without resizing
                SaveCompressed(image, destinationPath);
            }
        }
    }
    static void SaveCompressed(Image image, string destinationPath)
    {
        string ext = Path.GetExtension(destinationPath).ToLower();

        if (ext == ".jpg" || ext == ".jpeg")
        {
            var qualityParam = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 75L); // Adjust quality
            var jpegCodec = GetEncoder(ImageFormat.Jpeg);
            var encoderParams = new EncoderParameters(1);
            encoderParams.Param[0] = qualityParam;

            image.Save(destinationPath, jpegCodec, encoderParams);
        }
        // else if (ext == ".png")
        // {
        //     //image.Save(destinationPath, ImageFormat.Png);
        //      var newPath = Path.ChangeExtension(destinationPath, ".jpg");

        //         var qualityParam = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 75L);
        //         var jpegCodec = GetEncoder(ImageFormat.Jpeg);
        //         var encoderParams = new EncoderParameters(1);
        //         encoderParams.Param[0] = qualityParam;

        //         image.Save(newPath, jpegCodec, encoderParams);
        // }
    }
     static ImageCodecInfo GetEncoder(ImageFormat format)
    {
        ImageCodecInfo[] codecs = ImageCodecInfo.GetImageDecoders();
        foreach (var codec in codecs)
        {
            if (codec.FormatID == format.Guid)
            {
                return codec;
            }
        }
        return null;
    }

    static void Main()
    {
        string sourceFolder = @"C:\Websites\LSS\UI\PropertyImages"; 
        string destinationFolder = @"C:\Websites\LSS\UI\PropertyThumbnailImages";  

        //local testing
        // string sourceFolder = @"C:\Users\AI\OneDrive\Desktop\Self Storage Images";
        // string destinationFolder = @"C:\Users\AI\OneDrive\Desktop\Self Storage Images\Resized";

       if (!Directory.Exists(destinationFolder))
        {
            Directory.CreateDirectory(destinationFolder);
        }

        string[] files = Directory.GetFiles(sourceFolder, "*.*", SearchOption.TopDirectoryOnly);
        int processed = 0;

        foreach (var file in files)
        {
            string ext = Path.GetExtension(file).ToLower();
            if (ext == ".jpg" || ext == ".jpeg"|| ext == ".png" )//
            {
                try
                {
                    if (ext == ".png")
                    {
                        File.Copy(file,  Path.Combine(destinationFolder, Path.GetFileName(file)), overwrite: true);
                        Console.WriteLine($"Copied PNG without change: {Path.GetFileName(file)}");
                    }else{
                        ProcessImage(file, Path.Combine(destinationFolder, Path.GetFileName(file)));
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Skipping invalid image {Path.GetFileName(file)}: {ex.Message}");
                }
            }
             processed++;

                    // Force garbage collection every 100 images
                    if (processed % 100 == 0)
                    {
                        Console.WriteLine($"Processed {processed} images...");
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                    }
        }

        Console.WriteLine("All images resized!");
    }
}