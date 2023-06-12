module Game

open Microsoft.Xna.Framework
open Microsoft.Xna.Framework.Graphics
open Microsoft.Xna.Framework.Content
open Microsoft.Xna.Framework.Input

type Isomorphism<'a, 'b> = ('a -> 'b) * ('b -> 'a)

type Game1() as this = 
    inherit Game()

    let _graphics = new GraphicsDeviceManager(this) 
    let mutable _spriteBatch = Unchecked.defaultof<SpriteBatch> 

    let mutable _ballTexture = Unchecked.defaultof<Texture2D> 
    let mutable _ballPosition = Unchecked.defaultof<Vector2>
    let mutable _ballSpeed = 0.0f

    let mutable _additionalContentManager = Unchecked.defaultof<ContentManager>

    do this.Content.RootDirectory <- "Content"
       
       _additionalContentManager <- new ContentManager(this.Services);
       _additionalContentManager.RootDirectory <- this.Content.RootDirectory

    override this.Initialize() = 
        
        // TODO: Add your initialization logic here

        _ballPosition <- new Vector2((_graphics.PreferredBackBufferWidth |> float32) / 2.0f, (_graphics.PreferredBackBufferHeight |> float32) / 2.0f)
        _ballSpeed <- 100.f

        base.Initialize()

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
            let kstate = Keyboard.GetState()
            if kstate.IsKeyDown(Keys.Up) then _ballPosition.Y <- _ballPosition.Y -  _ballSpeed * (float32)gameTime.ElapsedGameTime.TotalSeconds;
            if kstate.IsKeyDown(Keys.Down) then _ballPosition.Y <- _ballPosition.Y +  _ballSpeed * (float32)gameTime.ElapsedGameTime.TotalSeconds;
            if kstate.IsKeyDown(Keys.Left) then _ballPosition.X <- _ballPosition.X -  _ballSpeed * (float32)gameTime.ElapsedGameTime.TotalSeconds;
            if kstate.IsKeyDown(Keys.Right) then _ballPosition.X <- _ballPosition.X +  _ballSpeed * (float32)gameTime.ElapsedGameTime.TotalSeconds;
            base.Update(gameTime)
    
    override this.Draw(gameTime:GameTime) = 
        this.GraphicsDevice.Clear Color.CornflowerBlue
        
        // TODO: Add your drawing code here
        _spriteBatch.Begin()


        _spriteBatch.Draw(
            _ballTexture, 
            _ballPosition, 
            Unchecked.defaultof<System.Nullable<Rectangle>>, 
            Color.White, 
            0f,
            new Vector2((_ballTexture.Width |> float32)/ 2.0f, (float32 _ballTexture.Height |> float32)/ 2.0f),
            Vector2.One,
            SpriteEffects.None,
            0f
            )

        // _spriteBatch.Draw(_ballTexture, _ballPosition, Color.White);

        _spriteBatch.End()

        base.Draw(gameTime)

        ()