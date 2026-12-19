using System;
using _Recomind.Scripts.Core;
using _Recomind.Scripts.EventsData;
using _Recomind.Scripts.Util;

namespace _Recomind.Scripts.InitableSystems
{
    public class SaveManager : InitializableMonoBehaviour
    {
        private EventBus _eventBus;

        public override void Initialize()
        {
            _eventBus = ServiceLocator.GetSystem<EventBus>();

            _eventBus.Subscribe<CurrentProgressEvent>(SaveCurrentLevelProgressAsync);
            _eventBus.Subscribe<PlayerSettingsEvent>(SavePlayerSettingsAsync);

            //TODO add reading current values from prefs and setup game with that info
        }

        //TODO check if should replace with UniTask or smth
        private async void SaveCurrentLevelProgressAsync(CurrentProgressEvent data)
        {
            throw new NotImplementedException();
        }

        //TODO check if should replace with UniTask or smth
        private async void SavePlayerSettingsAsync(PlayerSettingsEvent data)
        {
            throw new NotImplementedException();
        }
    }
}