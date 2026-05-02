using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace ShootingGallery
{
    public class Game1 : Game
    {
        const int TARGET_RADIUS = 45;

        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        bool mouseReleased = true;
        int score = 0;
        double timer = 10;

        Texture2D targetSprite;
        Texture2D crosshairsSprite;
        Texture2D backgroundSprite;
        SpriteFont gameFont;

        Vector2 targetPosition = new Vector2(300, 300);
        MouseState mouseState;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = false;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            targetSprite = Content.Load<Texture2D>("target");
            crosshairsSprite = Content.Load<Texture2D>("crosshairs");
            backgroundSprite = Content.Load<Texture2D>("sky");
            gameFont = Content.Load<SpriteFont>("galleryFont");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            if (timer > 0)
                timer -= gameTime.ElapsedGameTime.TotalSeconds;

            if (timer < 0)
                timer = 0;

            mouseState = Mouse.GetState();

            if (mouseState.LeftButton == ButtonState.Pressed && mouseReleased)
            {
                float mouseTargetDistance = Vector2.Distance(targetPosition, mouseState.Position.ToVector2());

                if (mouseTargetDistance < TARGET_RADIUS && timer > 0)
                {
                    score++;

                    Random random = new Random();
                    targetPosition.X = random.Next(0, _graphics.PreferredBackBufferWidth);
                    targetPosition.Y = random.Next(0, _graphics.PreferredBackBufferHeight);
                }
                
                mouseReleased = false;
            }

            if (mouseState.LeftButton == ButtonState.Released)
                mouseReleased = true;

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _spriteBatch.Begin();

            _spriteBatch.Draw(backgroundSprite, new Vector2(0, 0), Color.White);
            _spriteBatch.DrawString(gameFont, "Score: " + score.ToString(), new Vector2(3, 3), Color.White);
            _spriteBatch.DrawString(gameFont, "Time: " + Math.Ceiling(timer).ToString(), new Vector2(3, 40), Color.White);

            if (timer > 0)
                _spriteBatch.Draw(targetSprite, new Vector2(targetPosition.X - TARGET_RADIUS, targetPosition.Y - TARGET_RADIUS), Color.White);
            else
                _spriteBatch.DrawString(gameFont, "Game Over. Total Score: " + score, new Vector2(200, 200), Color.Yellow);

            _spriteBatch.Draw(crosshairsSprite, new Vector2(mouseState.X - 25, mouseState.Y - 25), Color.White);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
