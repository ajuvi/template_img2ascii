/*
 * Executar la comanda següent per instal·lar la llibreria Drawing
 * 
 * > dotnet add package System.Drawing.Common
 */

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace Image2Ascii
{
    public class ImageReader
    {
        private String pathImage;
        private Bitmap bitmap;

        public ImageReader(String pathImage)
        {
            this.pathImage = pathImage;
            this.bitmap = new Bitmap(pathImage);
        }

        public String PathImage
        {
            get { return this.pathImage; }
        }
        public int Width
        {
            get { return this.bitmap.Width; }
        }
        public int Height
        {
            get { return this.bitmap.Height; }
        }
        private Color GetPixel(int x, int y)
        {
            if (!IsPixelValid(x, y))
                throw new Exception("Les coordenades del pixel no són correctes");

            return bitmap.GetPixel(x, y);
        }

        private bool IsPixelValid(int x, int y)
        {
            return x >= 0 && x < bitmap.Width && y >= 0 && y < bitmap.Height;
        }

        public Color GetAverageColor(int startX, int startY, int blockSize)
        {
            int sumR = 0, sumG = 0, sumB = 0;
            int count = 0;

            for (int i = startX; i < startX + blockSize; i++)
            {
                for (int j = startY; j < startY + blockSize; j++)
                {
                    if (IsPixelValid(i, j))
                    {
                        Color pixel = GetPixel(i, j);
                        sumR += pixel.R;
                        sumG += pixel.G;
                        sumB += pixel.B;
                        count++;
                    }
                }
            }

            Color avgColor = Color.FromArgb(0, 0, 0);
            if (count!=0) 
                avgColor = Color.FromArgb(sumR / count, sumG / count, sumB / count);

            return avgColor;
        }

    }
}