// Holden Ernest - 8/17/2026 -- Builder for any Character object
//                          -> File of ALL characters -> Character Save[] -> Character.
//                          -> Characters get saved to a gamestate save file.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using CsvHelper.Configuration.Attributes;

namespace AdvCore.Builders;

public class CharacterBuilder {
    
    private static readonly string listFile = "Data/effects.json";
    // TODO: gamestate file needs to load/update these before default values (listFile) is used

    private static Dictionary<int,CharacterSave> dict = [];

    public CharacterBuilder() {
        if (dict.Count < 1) {
            throw new Exception("Item list has not been loaded before attempting to build");
        }
    }

    public Character FromID(int id) {
        if (id == 0 || !dict.ContainsKey(id)) return Character.NullCharacter;

        if (dict.Count < 1) {
            throw new Exception("Effect list has not been loaded before attempting to build");
        }
        CharacterSave cloned = dict[id].Clone();
        return cloned.character;
    }
    public static void LoadList() {
        Character.NullCharacter = new NullCharacter(-1);
        // Loaded from Database.cs
        string filePath = Path.Combine(Core.Content.RootDirectory, listFile);
        string jsonString = File.ReadAllText(filePath);

        JsonSerializerOptions options = new JsonSerializerOptions {IncludeFields = true};
        options.Converters.Add(new JsonStringEnumConverter());
        CharacterList data = JsonSerializer.Deserialize<CharacterList>(jsonString, options);

        if (data is null) {
            throw new FileLoadException();
        }

        data.AddAllToDict(dict);
    }
}

public class CharacterList {
    public CharacterSave[] main;
    // important distinction: These are the character IDS. Not actual individual character saves.
    // (not to be confused with gamestate saves)
    public void AddAllToDict(Dictionary<int, CharacterSave> dict) {
        foreach (CharacterSave c in main) {
            AddToDict(dict, c.character.ID, c);
        }
    }
    private void AddToDict(Dictionary<int, CharacterSave> dict, int id, CharacterSave e) {
        if (dict.ContainsKey(e.character.ID)) {
            Console.WriteLine("ERROR: duplicate character ID");
            return;
        }
        dict.Add(e.character.ID, e);
    }
}