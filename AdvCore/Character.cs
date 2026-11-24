// Holden Ernest - 8/16/2026 - This contains everything that has to do with a specific Character

using AdvCore.Graphics;
using AdvCore.Input;
using AdvCore.Skills;
using AdvCore.StatCore;
using AdvCore.UI;
using AdvCore.Items;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using AdvCore.UI.Components;
using AdvCore.Effects;
using System;

namespace AdvCore;

public class Character : GameObject
{
    public CharacterModel model;
    protected Controller controls;
    protected Inventory inventory;
    private Skillbook skillbook;
    public StatSheet statSheet;
    public UICharacterManager uiManager;
    public EffectManager effectManager;

    public readonly int ID;
    public enum saveState {NONE, FULL, PARTIAL}; // different save configurations can be used. Full is obvious, save everything I can and never remove it. I'm sure there will be other reasons to save in a unique way
    public string name {get; init; }
    public string title {get; init; }
    public string desc {get; init; }
    public Team team {get; init; }


    public static Character NullCharacter;

    public static Character FromSaveFile(int id) {
        // generate a new Character loaded with its save state.
        //TODO CharacterBuilder.cs
        Character car = new Character(id);
        car.inventory = Inventory.FromSaveFile(id);
        car.inventory.SetupUser(car);
        return car;
    }

    public Character(int id)
    {
        // This ID probably wont actually be used. since its loaded from the CharacterSave
        // TODO REMOVE id
        model = new CharacterModel();
        inventory = Inventory.FromSaveFile(id);
        inventory.SetupUser(this);
        uiManager = new UICharacterManager(this);
        statSheet = new StatSheet(this);
        effectManager = new EffectManager(this);
    }

    // START - basic methods
    public Vector2 getPosition()
    {
        // returns the world position of this character.
        return controls.getPosition();
    }
    // END - basic methods

    // START - IMPORTANT UPDATE FUNCTIONS
    public void Update(GameTime gameTime)
    {
        controls.Update(gameTime);
        model.Update(gameTime);
        effectManager.Update(gameTime);
        uiManager.Update(gameTime);

    }
    public void LoadContent()
    {
        model.LoadContent();
        statSheet.LoadContent();
    }
    public void Draw()
    {
        model.Draw(controls.getPosition(), new Vector2(1,1));
    }
    public override void Destroy() {
        //! TODO destroy
        base.Destroy();
    }
    // END -IMPORTANT UPDATE FUNCTIONS

    // START DAMAGE
    public void TakeDamage(Character caster, int damage, DamageType type) {
        statSheet.TakeDamage(caster, damage, type);
    }
    // END DAMAGE
}

public class NullCharacter : Character {
    public NullCharacter(int id):base(id) {
        if (NullCharacter != null)
        {
            throw new InvalidOperationException($"Only a single Null Character instance can be created");
        }
    }
}