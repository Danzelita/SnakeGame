using _Project.Scripts.Game.Gameplay.Foods.Services;
using _Project.Scripts.Game.Gameplay.Snakes.Services;
using Reflex.Core;
using Reflex.Enums;

namespace _Project.Scripts.Game.Gameplay.Root
{
    public class GameplayInstaller : IInstaller
    {
        public void InstallBindings(ContainerBuilder builder)
        {
            RegisterSnakeService(builder);
            
            RegisterSnakeFactory(builder);
            
            RegisterFoodService(builder);
        }

        private void RegisterSnakeService(ContainerBuilder builder) => 
            builder.RegisterType(typeof(SnakeService), new[] { typeof(SnakeService) }, Lifetime.Singleton, Resolution.Lazy);
        
        private void RegisterSnakeFactory(ContainerBuilder builder) => 
            builder.RegisterType(typeof(SnakeFactory), new[] { typeof(SnakeFactory) }, Lifetime.Singleton, Resolution.Lazy);
        
        private void RegisterFoodService(ContainerBuilder builder) => 
            builder.RegisterType(typeof(FoodService), new[] { typeof(FoodService) }, Lifetime.Singleton, Resolution.Lazy);
    }
}