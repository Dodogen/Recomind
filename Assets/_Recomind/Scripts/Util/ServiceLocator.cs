using _Recomind.Scripts.Core;

namespace _Recomind.Scripts.Util
{
    public static class ServiceLocator
    {
        private static InitializationContext _context;

        public static void Initialize(InitializationContext context)
        {
            _context = context;
        }

        //TODO make async
        public static T GetSystem<T>() where T : class, IInitializable
        {
            return _context.Get<T>();
        }
    }
}