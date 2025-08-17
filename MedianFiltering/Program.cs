
Pixel[,] pixels = { { new Pixel { red = 5, green = 1, blue = 1 }, new Pixel { red = 1, green = 2, blue = 1 }, new Pixel { red = 1, green = 3, blue = 1 } },
                    { new Pixel { red = 1, green = 4, blue = 1 }, new Pixel { red = 1, green = 1, blue = 1 }, new Pixel { red = 6, green = 1, blue = 1 } },
                    { new Pixel { red = 7, green = 1, blue = 1 }, new Pixel { red = 1, green = 8, blue = 1 }, new Pixel { red = 1, green = 9, blue = 1 } } };

PrintArray(pixels);
Console.WriteLine();
PrintArray(MedianFiltering(pixels));




Pixel[,] MedianFiltering(Pixel[,] pixels)  
{
    var sortedPixels = pixels.Cast<Pixel>()
                             .OrderBy(p => p.Amount())
                             .ToArray();

    var medianElement = sortedPixels[sortedPixels.Count() / 2];

    pixels[pixels.GetLength(0) / 2, pixels.GetLength(1) / 2] = medianElement;

    return pixels;
}

void PrintArray(Pixel[,] array)
{
    int rows = array.GetUpperBound(0) + 1;
    int columns = array.Length / rows;

    for (int i = 0; i < rows; i++)
    {
        for (int j = 0; j < columns; j++)
            Console.Write($"{array[i, j].Amount()} \t");

        Console.WriteLine();
    }
}
