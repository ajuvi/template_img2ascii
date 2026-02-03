namespace Image2Ascii
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String pathImage = null;
            String output = null;
            int blockSize = 4;

            if (args.Length == 0)
            {
                // lectura del path
                Console.Write("Path de la imatge: ");
                pathImage = Console.ReadLine();

                // lectura del block size
                Console.Write("Block size [4]: ");
                string str = Console.ReadLine();
                if(str!="") blockSize = Convert.ToInt32(str);
            }
            else
            {
                for(int i = 0; i < args.Length; i++)
                {
                    switch (args[i])
                    {
                        case "--image":
                        case "-i":
                            pathImage = args[++i];  
                            break;
                        case "--blockSize":
                        case "-bs":
                            blockSize = Convert.ToInt32(args[++i]);
                            break;
                        case "--ouput":
                        case "-o":
                            output = args[++i];
                            break;
                        default:
                            pathImage = args[i];
                            break;
                    }
                }
            }

            // processar la tranformació
            ProcesarImatgeAscii(pathImage, blockSize, output);
        }

        public static void ProcesarImatgeAscii(String pathImage, int blockSize, string output)
        {
            ImageReader reader = new ImageReader(pathImage);
            ImageAsciiTransformer trans = new ImageAsciiTransformer(reader, blockSize);
            String imatgeAscii = trans.Convert2String();
            Console.WriteLine(imatgeAscii);

            if (output != null)
            {
                EscriureImatge(imatgeAscii, output);
            }
        }

        public static void EscriureImatge(String imatgeAscii, String output)
        {
            Console.WriteLine("Funció de guardar a fitxer no implementada.");
        }

    }
}
