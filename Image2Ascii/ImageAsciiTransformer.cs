using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Image2Ascii
{
    public class ImageAsciiTransformer
    {
        private static char[] caractersAscii = ['@', '%', '#', '*', '+', '=', '-', ':', '.', ' '];
        const int BLOCKSIZE_DEFAULT = 4;

        private ImageReader imgReader;
        private int blockSize;

        public ImageAsciiTransformer(ImageReader img, int blockSize = BLOCKSIZE_DEFAULT)
        {
            this.imgReader = img;
            this.blockSize = blockSize;
        }

        public char[][] Convert()
        {
            char[][] mat = GenerarMatriu();

            for (int y = 0; y < mat.Length; y++)
            {
                for (int x = 0; x < mat[y].Length; x++)
                {
                    Color cBlock = imgReader.GetAverageColor(x * blockSize-blockSize/2, y * blockSize - blockSize / 2, blockSize);
                    mat[y][x] = Color2Char(cBlock);
                }
            }

            return mat;
        }

        public string Convert2String()
        {
            char[][] mat = Convert();
            StringBuilder sb = new StringBuilder();

            for (int y = 0; y < mat.Length; y++)
            {
                for (int x = 0; x < mat[y].Length; x++)
                {
                    sb.Append(mat[y][x]);
                }
                sb.Append('\n');
            }

            return sb.ToString();
        }

        private char[][] GenerarMatriu()
        {
            char[][] mat = new char[imgReader.Height / blockSize][];
            for (int columnes = 0; columnes < mat.Length; columnes++)
            {
                mat[columnes] = new char[imgReader.Width / blockSize];
            }

            return mat;
        }

        private char Color2Char(Color color)
        {
            int gris = (int)(color.R + color.G + color.B) / 3;
            int pos = gris * (caractersAscii.Length - 1) / 255;
            return caractersAscii[pos];
        }
    }
}
