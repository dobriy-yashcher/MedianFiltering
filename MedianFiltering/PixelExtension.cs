public static class PixelExtension    
{
    public static int Amount(this Pixel value)
    {
        return value.red + value.green + value.blue;
    }
}
