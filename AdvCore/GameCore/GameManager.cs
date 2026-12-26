// Holden Ernest - 10/3/2026 - This represents the playable game session. This should be instanced behind a menu button.
//                             Perhaps for networking, a NetworkGameManager can be made as child?


using System.Collections.Generic;
using AdvCore;
using AdvCore.Builders;
using AdvCore.Chat;
using AdvCore.UI.Screens;
using Microsoft.Xna.Framework;
using AdvNetwork;

namespace AdvCore.GameCore;

public class GameManager {

    private Player player;
    public static ChatManager chat;
    private MainScreen mainScreen;
    private AdvNetwork.Client networkClient;


    // game object array for all entities.

    private List<Character> savedCharcters;

    public GameManager() {
        
    }


    private void Init() {
        mainScreen = new MainScreen();
        Core.GumUI.Root.AddChild(mainScreen);
    }

    public void LoadContent() {
        Init();
        // this should load all information about a single session. Most generic information is already preloaded on game init.
        player = new Player();
        player.LoadContent();

        chat = new ChatManager(mainScreen.ChatInterfaceInstance);

        // TODO: IF this is a network game.
        startNetwork();
    }

    public void Update(GameTime gameTime) {
        player.Update(gameTime);
        UpdateCharacters(gameTime);
    }

    public void Draw(GameTime gameTime) {
        player.Draw();
    }

    private void startNetwork() {
        networkClient = new Client();

        networkClient.Connect();
    }

    public void UpdateCharacters(GameTime gameTime) {
        if (savedCharcters is null) return;
        foreach (Character c in savedCharcters) {
            c.Update(gameTime);
        }
    }

    public void LoadCharacters() {
        // for now I'll manually load some. Instead, later these characters will be determined
        // from within a gamestate file or something.
        savedCharcters = new List<Character>();

        CharacterBuilder cb = new CharacterBuilder();

        savedCharcters.Add(cb.FromID(5));
        //savedCharcters.Add(cb.FromID(6));

    }
}