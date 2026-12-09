using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace AbibacGame.Editor
{
    /// <summary>
    /// Menu « Abibac > Générer les sprites provisoires » : dessine les sprites pixel art du proto à partir
    /// de grilles de caractères (un caractère = un pixel, une couleur de la palette) et les écrit en PNG
    /// dans Art/Sprites. PixelArtImporter règle ensuite leur import (16 px = 1 unité, filtre Point).
    ///
    /// Pour retoucher un sprite : modifie sa grille, relance le menu. Un PNG existant est ÉCRASÉ ;
    /// quand tu dessineras tes propres sprites (Aseprite, Piskel…), n'utilise plus ce menu, ou retire
    /// le sprite concerné de la liste.
    /// </summary>
    public static class PlaceholderSpriteGenerator
    {
        private const string SpritesFolder = "Assets/_Project/Art/Sprites";

        private static readonly Dictionary<char, Color32> Palette = new Dictionary<char, Color32>
        {
            { '.', new Color32(0, 0, 0, 0) }, // transparent
            { 'k', new Color32(34, 32, 52, 255) }, // contour
            { 'w', new Color32(255, 255, 255, 255) }, // blanc (teinté par la motivation pour les élèves)
            { 'l', new Color32(205, 205, 215, 255) }, // ombre claire
            { 's', new Color32(240, 196, 160, 255) }, // peau
            { 'S', new Color32(196, 150, 118, 255) }, // peau ombrée
            { 'b', new Color32(94, 63, 42, 255) }, // cheveux bruns
            { 'y', new Color32(230, 190, 90, 255) }, // cheveux blonds
            { 'g', new Color32(120, 120, 130, 255) }, // cheveux gris
            { 'r', new Color32(178, 62, 62, 255) }, // rouge
            { 'u', new Color32(62, 92, 160, 255) }, // bleu
            { 'n', new Color32(40, 52, 90, 255) }, // bleu nuit
            { 'v', new Color32(82, 130, 82, 255) }, // vert
            { 'd', new Color32(139, 94, 60, 255) }, // bois
            { 'D', new Color32(104, 68, 42, 255) }, // bois sombre
            { 'e', new Color32(166, 116, 76, 255) }, // bois clair
            { 'c', new Color32(46, 82, 62, 255) }, // tableau vert
            { 'C', new Color32(36, 64, 48, 255) }, // tableau sombre
            { 'f', new Color32(226, 214, 186, 255) }, // sol clair
            { 'F', new Color32(208, 194, 164, 255) }, // sol joint
            { 't', new Color32(196, 210, 222, 255) }, // carrelage
            { 'T', new Color32(170, 186, 200, 255) }, // joint de carrelage
            { 'p', new Color32(240, 232, 210, 255) }, // papier
            { 'm', new Color32(110, 150, 200, 255) }, // mer sur la carte
            { 'o', new Color32(200, 120, 60, 255) }, // orange
            { 'a', new Color32(170, 210, 235, 255) }, // vitre
            { 'A', new Color32(130, 180, 215, 255) }, // vitre ombrée
            { 'q', new Color32(172, 166, 150, 255) }, // lino clair
            { 'Q', new Color32(150, 144, 130, 255) }, // lino sombre
            { 'x', new Color32(150, 92, 78, 255) }, // brique
            { 'X', new Color32(110, 70, 62, 255) }, // joint de brique
        };

        private static readonly Dictionary<string, string[]> Sprites = new Dictionary<string, string[]>
        {
            // Élève vu de face, en blanc : la vue le teinte selon sa motivation.
            {
                "Student", new[]
                {
                    "................",
                    ".....kkkkkk.....",
                    "....kwwwwwwk....",
                    "...kwwwwwwwwk...",
                    "...kwkwwwwkwk...",
                    "...kwwwwwwwwk...",
                    "...kwwwkkwwwk...",
                    "....kwwwwwwk....",
                    ".....kkkkkk.....",
                    "....kwwwwwwk....",
                    "...kwwwwwwwwk...",
                    "..kwlwwwwwwlwk..",
                    "..kwlwwwwwwlwk..",
                    "..kkkwwwwwwkkk..",
                    "....kllkkllk....",
                    "....kkk..kkk....",
                }
            },
            // Élève 1 : cheveux bruns, pull orange.
            {
                "Student1", new[]
                {
                    "................",
                    ".....kkkkkk.....",
                    "....kbbbbbbk....",
                    "...kbbssssbbk...",
                    "...kbskssksbk...",
                    "...kbssssssbk...",
                    "...kbsssSssbk...",
                    "....kssssssk....",
                    ".....kkkkkk.....",
                    "....kooooook....",
                    "...kooooooook...",
                    "..ksoooooooosk..",
                    "..ksoooooooosk..",
                    "..kkkooooookkk..",
                    "....knnkknnk....",
                    "....kkk..kkk....",
                }
            },
            // Élève 2 : cheveux blonds, pull bleu.
            {
                "Student2", new[]
                {
                    "................",
                    ".....kkkkkk.....",
                    "....kyyyyyyk....",
                    "...kyyssssyyk...",
                    "...kyskssksyk...",
                    "...kyssssssyk...",
                    "...kysssSssyk...",
                    "....kssssssk....",
                    ".....kkkkkk.....",
                    "....kuuuuuuk....",
                    "...kuuuuuuuuk...",
                    "..ksuuuuuuuusk..",
                    "..ksuuuuuuuusk..",
                    "..kkkuuuuuukkk..",
                    "....knnkknnk....",
                    "....kkk..kkk....",
                }
            },
            // Élève 3 : cheveux foncés, pull vert.
            {
                "Student3", new[]
                {
                    "................",
                    ".....kkkkkk.....",
                    "....kDDDDDDk....",
                    "...kDDssssDDk...",
                    "...kDskssksDk...",
                    "...kDssssssDk...",
                    "...kDsssSssDk...",
                    "....kssssssk....",
                    ".....kkkkkk.....",
                    "....kvvvvvvk....",
                    "...kvvvvvvvvk...",
                    "..ksvvvvvvvvsk..",
                    "..ksvvvvvvvvsk..",
                    "..kkkvvvvvvkkk..",
                    "....knnkknnk....",
                    "....kkk..kkk....",
                }
            },
            // Élève 4 : cheveux roux, pull rouge.
            {
                "Student4", new[]
                {
                    "................",
                    ".....kkkkkk.....",
                    "....kooooook....",
                    "...koossssook...",
                    "...koskssksok...",
                    "...kossssssok...",
                    "...kosssSssok...",
                    "....kssssssk....",
                    ".....kkkkkk.....",
                    "....krrrrrrk....",
                    "...krrrrrrrrk...",
                    "..ksrrrrrrrrsk..",
                    "..ksrrrrrrrrsk..",
                    "..kkkrrrrrrkkk..",
                    "....knnkknnk....",
                    "....kkk..kkk....",
                }
            },
            // Mme Piou : cheveux bruns, tenue verte, une carte sous le bras.
            {
                "TeacherPiou", new[]
                {
                    "................",
                    ".....kkkkkk.....",
                    "....kbbbbbbk....",
                    "...kbbssssbbk...",
                    "...kbskssksbk...",
                    "...kbssssssbk...",
                    "...kbsssSssbk...",
                    "....kbssssbk....",
                    ".....kkkkkk.....",
                    "....kvvvvvvk....",
                    "...kvvvvvvvvk...",
                    "..kpmpvvvvvvsk..",
                    "..kmpmvvvvvvsk..",
                    "..kkkvvvvvvkkk..",
                    "....knnkknnk....",
                    "....kkk..kkk....",
                }
            },
            // Mme Riehm : cheveux blonds, tenue rouge, un livre.
            {
                "TeacherRiehm", new[]
                {
                    "................",
                    ".....kkkkkk.....",
                    "....kyyyyyyk....",
                    "...kyyssssyyk...",
                    "...kyskssksyk...",
                    "...kyssssssyk...",
                    "..kyysssSssyyk..",
                    "..kyykssssyyk...",
                    ".....kkkkkk.....",
                    "....krrrrrrk....",
                    "...krrrrrrrrk...",
                    "..ksrrrrrrkuuk..",
                    "..ksrrrrrrkuuk..",
                    "..kkkrrrrrkkkk..",
                    "....knnkknnk....",
                    "....kkk..kkk....",
                }
            },
            // M. Griek : cheveux gris, lunettes, veste bleue, un journal.
            {
                "TeacherGriek", new[]
                {
                    "................",
                    ".....kkkkkk.....",
                    "....kggggggk....",
                    "...kgssssssgk...",
                    "...kkkkskkkkk...",
                    "...ksksssksk....",
                    "...kssssSsssk...",
                    "....kssssssk....",
                    ".....kkkkkk.....",
                    "....kuuuuuuk....",
                    "...kuuuwwuuuk...",
                    "..ksuuuwwuupk...",
                    "..ksuuuuuupkpk..",
                    "..kkkuuuuukkkk..",
                    "....knnkknnk....",
                    "....kkk..kkk....",
                }
            },
            // Table d'élève vue de dessus.
            {
                "Desk", new[]
                {
                    "................",
                    "................",
                    "kkkkkkkkkkkkkkkk",
                    "keeeeeeeeeeeeeek",
                    "kedddddddddddddk",
                    "kedddpppddddddDk",
                    "kedddpppddddddDk",
                    "kedddddddddddddk",
                    "kDDDDDDDDDDDDDDk",
                    "kkkkkkkkkkkkkkkk",
                    ".kDk........kDk.",
                    ".kDk........kDk.",
                    ".kkk........kkk.",
                    "................",
                    "................",
                    "................",
                }
            },
            // Bureau du prof (32 × 16).
            {
                "TeacherDesk", new[]
                {
                    "................................",
                    "kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk",
                    "keeeeeeeeeeeeeeeeeeeeeeeeeeeeeek",
                    "kedddddddddddddddddddddddddddddk",
                    "kedddpppppddddddddddddddkkkddddk",
                    "kedddpppppddddddddddddddkoodddDk",
                    "kedddpppppddddddddddddddkkkddddk",
                    "kedddddddddddddddddddddddddddddk",
                    "kDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDk",
                    "kDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDk",
                    "kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk",
                    ".kDk........................kDk.",
                    ".kDk........................kDk.",
                    ".kkk........................kkk.",
                    "................................",
                    "................................",
                }
            },
            // Tableau (48 × 16), avec quelques lignes écrites à la craie.
            {
                "Board", new[]
                {
                    "kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk",
                    "kDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDk",
                    "kDccccccccccccccccccccccccccccccccccccccccccccDk",
                    "kDccwwwwccccccccccccccccccccccccccccccccccccccDk",
                    "kDccccccwwwwwwccccccccccccccccccccccccccccccccDk",
                    "kDccccccccccccccccccccccccccccccccccccccccccccDk",
                    "kDccwwwccccwwwwwccccccccccccccccccccccccccccccDk",
                    "kDccccccccccccccccccccccccccccccccccccccccccccDk",
                    "kDCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCDk",
                    "kDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDk",
                    "kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk",
                    "................................................",
                    "................................................",
                    "................................................",
                    "................................................",
                    "................................................",
                }
            },
            // Sol de la salle d'histoire : parquet (tuile répétée).
            {
                "FloorHistory", new[]
                {
                    "ffffffffFfffffff",
                    "ffffffffFfffffff",
                    "ffffffffFfffffff",
                    "FFFFFFFFFFFFFFFF",
                    "ffffFfffffffffff",
                    "ffffFfffffffffff",
                    "ffffFfffffffffff",
                    "FFFFFFFFFFFFFFFF",
                    "ffffffffffffFfff",
                    "ffffffffffffFfff",
                    "ffffffffffffFfff",
                    "FFFFFFFFFFFFFFFF",
                    "ffFfffffffffffff",
                    "ffFfffffffffffff",
                    "ffFfffffffffffff",
                    "FFFFFFFFFFFFFFFF",
                }
            },
            // Sol de la salle de littérature : carrelage (tuile répétée).
            {
                "FloorLiterature", new[]
                {
                    "tttttttTtttttttT",
                    "tttttttTtttttttT",
                    "tttttttTtttttttT",
                    "tttttttTtttttttT",
                    "tttttttTtttttttT",
                    "tttttttTtttttttT",
                    "tttttttTtttttttT",
                    "TTTTTTTTTTTTTTTT",
                    "tttttttTtttttttT",
                    "tttttttTtttttttT",
                    "tttttttTtttttttT",
                    "tttttttTtttttttT",
                    "tttttttTtttttttT",
                    "tttttttTtttttttT",
                    "tttttttTtttttttT",
                    "TTTTTTTTTTTTTTTT",
                }
            },
            // Affiche de la salle d'histoire : une carte.
            {
                "PosterHistory", new[]
                {
                    "kkkkkkkkkkkkkkkk",
                    "kppppppppppppppk",
                    "kpmmmmmmmmmmmmpk",
                    "kpmmvvvmmmmmmmpk",
                    "kpmvvvvvmmmvvmpk",
                    "kpmvvvvmmmvvvvpk",
                    "kpmmvvmmmmvvvmpk",
                    "kpmmmmmmmmmvmmpk",
                    "kpmmmvvvmmmmmmpk",
                    "kpmmvvvvvmmmmmpk",
                    "kpmmmmvvmmmmmmpk",
                    "kpmmmmmmmmmmmmpk",
                    "kppppppppppppppk",
                    "kkkkkkkkkkkkkkkk",
                    "................",
                    "................",
                }
            },
            // Affiche de la salle de littérature : un livre ouvert.
            {
                "PosterLiterature", new[]
                {
                    "kkkkkkkkkkkkkkkk",
                    "kuuuuuuuuuuuuuuk",
                    "kuuuuuuuuuuuuuuk",
                    "kukkkkkkkkkkkkuk",
                    "kukppppkkppppkuk",
                    "kukpkkpkkpkkpkuk",
                    "kukppppkkppppkuk",
                    "kukpkkpkkpkkpkuk",
                    "kukppppkkppppkuk",
                    "kukpkkpkkpkkpkuk",
                    "kukkkkkkkkkkkkuk",
                    "kuuuuuuuuuuuuuuk",
                    "kuuuuuuuuuuuuuuk",
                    "kkkkkkkkkkkkkkkk",
                    "................",
                    "................",
                }
            },
            // Porte (16 × 32).
            {
                "Door", new[]
                {
                    "kkkkkkkkkkkkkkkk",
                    "kDDDDDDDDDDDDDDk",
                    "kDeeeeeeeeeeeeDk",
                    "kDeddddddddddeDk",
                    "kDeddddddddddeDk",
                    "kDeddddddddddeDk",
                    "kDeddddddddddeDk",
                    "kDeddddddddddeDk",
                    "kDeddddddddddeDk",
                    "kDeddddddddddeDk",
                    "kDeeeeeeeeeeeeDk",
                    "kDeddddddddddeDk",
                    "kDeddddddddddeDk",
                    "kDeddddddddddeDk",
                    "kDeddddddddkkeDk",
                    "kDeddddddddkyeDk",
                    "kDeddddddddkkeDk",
                    "kDeddddddddddeDk",
                    "kDeddddddddddeDk",
                    "kDeddddddddddeDk",
                    "kDeeeeeeeeeeeeDk",
                    "kDeddddddddddeDk",
                    "kDeddddddddddeDk",
                    "kDeddddddddddeDk",
                    "kDeddddddddddeDk",
                    "kDeddddddddddeDk",
                    "kDeddddddddddeDk",
                    "kDeddddddddddeDk",
                    "kDeddddddddddeDk",
                    "kDeeeeeeeeeeeeDk",
                    "kDDDDDDDDDDDDDDk",
                    "kkkkkkkkkkkkkkkk",
                }
            },
            // Fenêtre (vitre à deux battants), posée sur les murs de côté.
            {
                "Window", new[]
                {
                    "kkkkkkkkkkkkkkkk",
                    "kppppppppppppppk",
                    "kpaaaaaapaaaaapk",
                    "kpawaaaapawaaapk",
                    "kpaawaaapaawaapk",
                    "kpaaawaapaaawapk",
                    "kpaaaaaapaaaaapk",
                    "kppppppppppppppk",
                    "kpaaaaaapaaaaapk",
                    "kpawaaaapawaaapk",
                    "kpaawaaapaawaapk",
                    "kpaaawaapaaawapk",
                    "kpAAAAAApAAAAApk",
                    "kppppppppppppppk",
                    "kkkkkkkkkkkkkkkk",
                    "................",
                }
            },
            // Horloge, au-dessus du tableau.
            {
                "Clock", new[]
                {
                    "................",
                    ".....kkkkkk.....",
                    "...kkwwwwwwkk...",
                    "..kwwwwwkwwwwk..",
                    "..kwwwwwkwwwwk..",
                    ".kwwwwwwkwwwwwk.",
                    ".kwkwwwwkwwwwkk.",
                    ".kwwwwwwkkkkwwk.",
                    ".kwwwwwwwwwwwwk.",
                    ".kwwwwwwwwwwwwk.",
                    "..kwwwwwwwwwwk..",
                    "..kwwwwwkwwwwk..",
                    "...kkwwwwwwkk...",
                    ".....kkkkkk.....",
                    "................",
                    "................",
                }
            },
            // Plante verte en pot, dans un coin de la salle.
            {
                "Plant", new[]
                {
                    "......kk..kk....",
                    ".....kvvkkvvk...",
                    "..kk.kvcvvcvk...",
                    ".kvvkkvvcvvk.kk.",
                    ".kvccvvvcvvkkvvk",
                    "..kvvcvvcvvvccvk",
                    "...kkvvvcvcvvvk.",
                    ".kkvvcvvccvvkk..",
                    "kvvvvvcvcvvvvk..",
                    ".kkkvvvcvcvkkk..",
                    "....kkkkkkkk....",
                    "....kooooooook..",
                    ".....koooooook..",
                    ".....koooooook..",
                    "......kooooook..",
                    "......kkkkkkkk..",
                }
            },
            // Casiers du couloir (deux portes).
            {
                "Locker", new[]
                {
                    "kkkkkkkkkkkkkkkk",
                    "kuuuuuukkuuuuuuk",
                    "kukkkkukkukkkkuk",
                    "kuuuuuukkuuuuuuk",
                    "kukkkkukkukkkkuk",
                    "kuuuuuukkuuuuuuk",
                    "kuuuuuukkuuuuuuk",
                    "kuuuulukkuuuuluk",
                    "kuuuulukkuuuuluk",
                    "kuuuuuukkuuuuuuk",
                    "kuuuuuukkuuuuuuk",
                    "kuuuuuukkuuuuuuk",
                    "knnnnnnkknnnnnnk",
                    "kkkkkkkkkkkkkkkk",
                    ".kk..........kk.",
                    "................",
                }
            },
            // Sol du couloir : lino en damier (tuile répétée).
            {
                "CorridorFloor", new[]
                {
                    "qqqqqqqqQQQQQQQQ",
                    "qqqqqqqqQQQQQQQQ",
                    "qqqqqqqqQQQQQQQQ",
                    "qqqqqqqqQQQQQQQQ",
                    "qqqqqqqqQQQQQQQQ",
                    "qqqqqqqqQQQQQQQQ",
                    "qqqqqqqqQQQQQQQQ",
                    "qqqqqqqqQQQQQQQQ",
                    "QQQQQQQQqqqqqqqq",
                    "QQQQQQQQqqqqqqqq",
                    "QQQQQQQQqqqqqqqq",
                    "QQQQQQQQqqqqqqqq",
                    "QQQQQQQQqqqqqqqq",
                    "QQQQQQQQqqqqqqqq",
                    "QQQQQQQQqqqqqqqq",
                    "QQQQQQQQqqqqqqqq",
                }
            },
            // Murs : briques (tuile répétée).
            {
                "WallTile", new[]
                {
                    "xxxxxxxXxxxxxxxX",
                    "xxxxxxxXxxxxxxxX",
                    "xxxxxxxXxxxxxxxX",
                    "XXXXXXXXXXXXXXXX",
                    "xxxXxxxxxxxXxxxx",
                    "xxxXxxxxxxxXxxxx",
                    "xxxXxxxxxxxXxxxx",
                    "XXXXXXXXXXXXXXXX",
                    "xxxxxxxXxxxxxxxX",
                    "xxxxxxxXxxxxxxxX",
                    "xxxxxxxXxxxxxxxX",
                    "XXXXXXXXXXXXXXXX",
                    "xxxXxxxxxxxXxxxx",
                    "xxxXxxxxxxxXxxxx",
                    "xxxXxxxxxxxXxxxx",
                    "XXXXXXXXXXXXXXXX",
                }
            },
        };

        [MenuItem("Abibac/Générer les sprites provisoires")]
        private static void Generate()
        {
            Directory.CreateDirectory(SpritesFolder);
            foreach (KeyValuePair<string, string[]> sprite in Sprites)
            {
                File.WriteAllBytes($"{SpritesFolder}/{sprite.Key}.png", Render(sprite.Value));
            }

            AssetDatabase.Refresh(); // Unity découvre les PNG et les importe (PixelArtImporter s'applique)
            Debug.Log($"{Sprites.Count} sprites provisoires écrits dans {SpritesFolder}.");
        }

        private static byte[] Render(string[] rows)
        {
            int width = 0;
            foreach (string row in rows)
            {
                width = Mathf.Max(width, row.Length);
            }

            int height = rows.Length;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            try
            {
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        char key = x < rows[y].Length ? rows[y][x] : '.';
                        // Les grilles se lisent de haut en bas, mais en texture la ligne 0 est en BAS : on inverse y.
                        texture.SetPixel(x, height - 1 - y, Palette[key]);
                    }
                }

                return texture.EncodeToPNG();
            }
            finally
            {
                Object.DestroyImmediate(texture); // texture temporaire : on libère la mémoire tout de suite
            }
        }
    }
}
