Pixel[,] pixels = { { new Pixel { red = 5, green = 1, blue = 1 }, new Pixel { red = 1, green = 2, blue = 1 }, new Pixel { red = 1, green = 3, blue = 1 } },
                    { new Pixel { red = 1, green = 4, blue = 1 }, new Pixel { red = 1, green = 1, blue = 1 }, new Pixel { red = 6, green = 1, blue = 1 } },
                    { new Pixel { red = 7, green = 1, blue = 1 }, new Pixel { red = 1, green = 8, blue = 1 }, new Pixel { red = 1, green = 9, blue = 1 } } };

PrintTwoDimensionalArray(pixels);
Console.WriteLine();
PrintTwoDimensionalArray(MedianFilter.Filter(pixels));

void PrintTwoDimensionalArray(Pixel[,] array)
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
