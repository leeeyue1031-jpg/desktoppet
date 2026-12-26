using System;
using System.IO;
using DesktopPet.Core;
using UnityEngine;

namespace DesktopPet.Data
{
    public sealed class SaveStore
    {
        public string Path { get; }
        public string Status { get; private set; } = "Local save ready";
        public bool ReadOnly { get; private set; }
        public SaveStore(string directory) { Path = System.IO.Path.Combine(directory, "pet-v1.json"); }
        public PetData Load()
        {
            if (!File.Exists(Path)) return new PetData();
            try { return Read(Path); }
            catch (NotSupportedException) { ReadOnly = true; Status = "Newer save version: writes disabled"; return new PetData(); }
            catch (Exception e)
            {
                Status = "Save damaged: " + e.GetType().Name;
                try
                {
                    File.Copy(Path, Path + ".damaged-" + DateTime.UtcNow.Ticks);
                    if (File.Exists(Path + ".bak")) { var recovered = Read(Path + ".bak"); Status += "; recovered backup"; return recovered; }
                }
                catch (Exception recovery) { ReadOnly = true; Status += "; recovery failed: " + recovery.GetType().Name; }
                return new PetData();
            }
        }
        static PetData Read(string path)
        {
            string json = File.ReadAllText(path);
            if (!json.TrimStart().StartsWith("{") || !json.Contains("\"version\"") || !json.Contains("\"id\"")) throw new InvalidDataException();
            var data = JsonUtility.FromJson<PetData>(json);
            if (data == null || string.IsNullOrEmpty(data.id)) throw new InvalidDataException();
            if (data.version > 1) throw new NotSupportedException();
            // v0 迁移保留已有属性；后续版本按递增分支迁移。
            data.version = 1;
            return data;
        }
        public bool Save(PetData data)
        {
            if (ReadOnly) return false;
            try
            {
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path));
                data.savedUtc = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                File.WriteAllText(Path + ".tmp", JsonUtility.ToJson(data, true));
                if (File.Exists(Path)) File.Replace(Path + ".tmp", Path, Path + ".bak");
                else File.Move(Path + ".tmp", Path);
                Status = "Saved locally"; return true;
            }
            catch (Exception e) { Status = "Save failed: " + e.GetType().Name; Debug.LogWarning(Status); return false; }
        }
    }
}
