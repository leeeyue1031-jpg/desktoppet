using UnityEditor;
using UnityEngine;

namespace DesktopPet.Editor
{
    public static class SleepSpriteImporter
    {
        const string Folder = "Assets/DesktopPet/Resources/Sleep";

        public static void Configure()
        {
            for (int sheet = 1; sheet <= 7; sheet++)
            {
                string path = $"{Folder}/spritesheet_{sheet}.png";
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;

                int count = sheet == 7 ? 2 : 4;
                int rows = sheet == 7 ? 1 : 2;
                var sprites = new SpriteMetaData[count];
                for (int slot = 0; slot < count; slot++)
                {
                    int frameNumber = (sheet - 1) * 4 + slot + 1;
                    int column = slot % 2;
                    int rowFromTop = slot / 2;
                    sprites[slot] = new SpriteMetaData
                    {
                        name = frameNumber.ToString("000"),
                        rect = new Rect(column * 720, (rows - 1 - rowFromTop) * 720, 720, 720),
                        alignment = (int)SpriteAlignment.Center,
                        pivot = new Vector2(.5f, .5f)
                    };
                }

                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 300;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Bilinear;
#pragma warning disable 618
                bool needsSliceUpdate = importer.spritesheet.Length != sprites.Length;
                if (!needsSliceUpdate)
                    for (int i = 0; i < sprites.Length; i++)
                        if (importer.spritesheet[i].rect != sprites[i].rect || importer.spritesheet[i].name != sprites[i].name)
                            needsSliceUpdate = true;

                // Unity 6 的旧 spritesheet setter 在切片数量不变时可能保留旧矩形；先切回 Single 强制清理。
                if (needsSliceUpdate && importer.spriteImportMode == SpriteImportMode.Multiple)
                {
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.SaveAndReimport();
                }
                importer.spriteImportMode = SpriteImportMode.Multiple;
                importer.spritesheet = sprites;
#pragma warning restore 618
                importer.SaveAndReimport();
            }
            AssetDatabase.SaveAssets();
            Debug.Log("DESKTOP_PET_SLEEP_SPRITES_OK");
        }
    }
}
