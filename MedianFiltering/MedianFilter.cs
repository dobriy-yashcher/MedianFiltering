public static class MedianFilter
{
    const int Dimension = 3;

    public static Pixel[,] Filter(Pixel[,] original)
    {
        var width = original.GetLength(0);
        var height = original.GetLength(1);
        var medianPixels = new Pixel[width, height];

        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                medianPixels[x, y] = GetMedianPixelValue(x, y, original);
        return medianPixels;
    }

    public static Pixel GetMedianPixelValue(int x, int y, Pixel[,] pixels)
    {
        var width = pixels.GetLength(0);
        var height = pixels.GetLength(1);
        var pixelValues = new List<Pixel>();

        for (int i = 0; i < Dimension; i++)
            for (int j = 0; j < Dimension; j++)
                if (IsPixelInsideBoundaries(x - 1 + i, y - 1 + j, width, height))
                    pixelValues.Add(pixels[x - 1 + i, y - 1 + j]);

        var sortedPixels = pixelValues.OrderBy(p => p.Amount()).ToArray();
        
        return sortedPixels[sortedPixels.Length / 2];
    }

    public static bool IsPixelInsideBoundaries(int x, int y, int width, int height)
    {
        return (x > -1 && y > -1) && (x < width && y < height);
    }
}
