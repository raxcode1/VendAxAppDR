using System;
using System.Collections.Generic;
using System.Drawing;

namespace PS07C3
{
    /// <summary>
    /// Generador propio de codigos de barra Code 128 (ISO/IEC 15417), sin librerias externas.
    /// Usa el juego B para texto y el juego C para tiradas de digitos.
    /// </summary>
    public static class CodigoBarras
    {
        private const int CambiaAC = 99, CambiaAB = 100, InicioB = 104, InicioC = 105, Fin = 106;

        // Ancho de cada barra y espacio (alternados) por simbolo: 0-105 datos e inicios, 106 fin.
        private static readonly string[] Patrones =
        {
            "212222","222122","222221","121223","121322","131222","122213","122312","132212","221213",
            "221312","231212","112232","122132","122231","113222","123122","123221","223211","221132",
            "221231","213212","223112","312131","311222","321122","321221","312212","322112","322211",
            "212123","212321","232121","111323","131123","131321","112313","132113","132311","211313",
            "231113","231311","112133","112331","132131","113123","113321","133121","313121","211331",
            "231131","213113","213311","213131","311123","311321","331121","312113","312311","332111",
            "314111","221411","431111","111224","111422","121124","121421","141122","141221","112214",
            "112412","122114","122411","142112","142211","241211","221114","413111","241112","134111",
            "111242","121142","121241","114212","124112","124211","411212","421112","421211","212141",
            "214121","412121","111143","111341","131141","114113","114311","411113","411311","113141",
            "114131","311141","411131","211412","211214","211232","2331112"
        };

        /// <summary>Dibuja solo las barras: 1 pixel por modulo, sin zona de silencio ni texto.</summary>
        /// <exception cref="ArgumentException">El texto tiene caracteres fuera del ASCII imprimible.</exception>
        public static Bitmap Generar(string texto, int altura)
        {
            List<int> simbolos = Codificar(texto);

            int ancho = 0;
            foreach (int s in simbolos)
                foreach (char c in Patrones[s]) ancho += c - '0';

            Bitmap bm = new Bitmap(ancho, altura);
            using (Graphics g = Graphics.FromImage(bm))
            {
                g.Clear(Color.White);
                int x = 0;
                foreach (int s in simbolos)
                {
                    string patron = Patrones[s];
                    for (int i = 0; i < patron.Length; i++)
                    {
                        int w = patron[i] - '0';
                        if (i % 2 == 0) g.FillRectangle(Brushes.Black, x, 0, w, altura);
                        x += w;
                    }
                }
            }
            return bm;
        }

        private static List<int> Codificar(string texto)
        {
            if (string.IsNullOrEmpty(texto)) throw new ArgumentException("El codigo esta vacio.");
            foreach (char c in texto)
                if (c < ' ' || c > '~')
                    throw new ArgumentException("Code 128 (B/C) solo admite ASCII imprimible.");

            var r = new List<int>();
            bool enC = false;
            int i = 0;
            while (i < texto.Length)
            {
                int digitos = 0;
                while (i + digitos < texto.Length && texto[i + digitos] >= '0' && texto[i + digitos] <= '9') digitos++;

                // El juego C compensa desde 4 digitos seguidos (o si el codigo completo son 2).
                bool usarC = enC ? digitos >= 2 : digitos >= 4 || (digitos == 2 && texto.Length == 2);

                if (r.Count == 0) r.Add(usarC ? InicioC : InicioB);
                else if (usarC != enC) r.Add(usarC ? CambiaAC : CambiaAB);
                enC = usarC;

                if (enC)
                {
                    r.Add((texto[i] - '0') * 10 + (texto[i + 1] - '0'));
                    i += 2;
                }
                else
                {
                    r.Add(texto[i] - ' ');
                    i++;
                }
            }

            int suma = r[0];
            for (int k = 1; k < r.Count; k++) suma += r[k] * k;
            r.Add(suma % 103);
            r.Add(Fin);
            return r;
        }
    }
}
