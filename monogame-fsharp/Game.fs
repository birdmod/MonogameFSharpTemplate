module Game

open Microsoft.Xna.Framework
open Microsoft.Xna.Framework.Graphics
open Microsoft.Xna.Framework.Content
open Microsoft.Xna.Framework.Input

type Game1() as this = 
    inherit Game()

    let _graphics = new GraphicsDeviceManager(this) 
    let mutable _spriteBatch = Unchecked.defaultof<SpriteBatch> 

    let mutable _ballTexture = Unchecked.defaultof<Texture2D> 

    do this.Content.RootDirectory <- "Content"

    override this.Initialize() = 
        base.Initialize()
        // TODO: Add your initialization logic here
        ()

    override this.LoadContent() = 
        // Create a new SpriteBatch, which can be used to draw textures.
        _spriteBatch <- new SpriteBatch(this.GraphicsDevice)

        _ballTexture <- this.Content.Load<Texture2D>("ball")
        // TODO: use x.Content to load your game content here   
        // On Windows you can load any PNG file directly as Texture2D

        // Read more about MonoGame's Content Pipeline: https://docs.monogame.net/articles/tools/mgcb_editor.html
        // Install it with package manager console: https://github.com/MonoGame/MonoGame/blob/develop/Documentation/articles/migrate_38.md
        ()

    override this.Update(gameTime:GameTime) = 
        let isExitRequested() = 
            GamePad.GetState(PlayerIndex.One).Buttons.Back = ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape)
        
        if isExitRequested() then this.Exit()
        else 
            // TODO: Add your update logic here
            base.Update(gameTime)
    
    override this.Draw(gameTime:GameTime) = 
        this.GraphicsDevice.Clear Color.CornflowerBlue
        
        // TODO: Add your drawing code here
        _spriteBatch.Begin()

        let posX = ((_graphics.GraphicsDevice.Viewport.Width |> float32) / 2.0f) - ((_ballTexture.Width |> float32) / 2.0f)
        let posY = ((_graphics.GraphicsDevice.Viewport.Height |> float32) / 2.0f) - ((_ballTexture.Height |> float32) / 2.0f)
        _spriteBatch.Draw(_ballTexture, new Vector2(posX, posY), Color.White)

        _spriteBatch.End()

        base.Draw(gameTime)

        ()