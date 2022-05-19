using System;
using Discord;
using Game.Scripts.Core.ModSystem;
using Game.Scripts.Core.ModSystem.Loaders;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Game.Scripts.Core.Integrations.Discord
{
    [DisallowMultipleComponent]
    public class DiscordBehaviour : MonoBehaviour
    {
#if UNITY_STANDALONE
        private static DiscordBehaviour _instance;
        
        [FoldoutGroup("GENERAL"), SerializeField] private string state;
        [FoldoutGroup("GENERAL"), SerializeField] private string details;
        [FoldoutGroup("GENERAL"), SerializeField] private string largeImage;
        [FoldoutGroup("GENERAL"), SerializeField] private string smallImage;
        
        [FoldoutGroup("LOBBY"), SerializeField] private int party;
        [FoldoutGroup("LOBBY"), SerializeField] private int partySize;
        
        [FoldoutGroup("CONFIG"), SerializeField] private float repeatRate = 1;
        [FoldoutGroup("CONFIG"), SerializeField] private float discordCheckRate = 2;
        
        [FoldoutGroup("DISCORD"), SerializeField] private string clientID = "931459073143103538";

        private long _timeStart;
        
        private global::Discord.Discord _discord;
        private ActivityManager _activityManager;
        private LobbyManager _lobbyManager;

        private Lobby _lobby;

        private void Awake()
        {
            if (_instance == false)
            {
                _instance = this;
                transform.SetParent(null);
                DontDestroyOnLoad(_instance);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            _timeStart = DateTimeOffset.Now.ToUnixTimeSeconds();

            GameSettings.DiscordRPUpdated += OnDiscordStatusUpdated;
        }

        private void OnDestroy()
        {
            GameSettings.DiscordRPUpdated -= OnDiscordStatusUpdated;

            _discord?.Dispose();
        }
        
        public static void SetState(string value)
        {
            _instance.state = value;
            
            _instance.UpdateActivity();
        }

        public static void SetDetails(string value)
        {
            _instance.details = value;
            
            _instance.UpdateActivity();
        }

        private void CreateClient()
        {
            try
            {
                _instance._discord = new global::Discord.Discord(long.Parse(_instance.clientID), (ulong) CreateFlags.NoRequireDiscord);
                
                _instance._activityManager = _instance._discord.GetActivityManager();
                _instance._lobbyManager = _instance._discord.GetLobbyManager();
                
                UpdateActivity();
            }
            catch
            {
                // ignored
            }
        }

        private void UpdateActivity()
        {
            var activity = new Activity
            {
                State = _instance.state,
                Details = _instance.details,
                Party =
                {
                    Id = "Test Party",
                    Size =
                    {
                        CurrentSize = _instance.party,
                        MaxSize = _instance.partySize
                    }
                },
                Secrets =
                {
                    Join = "Test Join",
                    Match = "Test Match"
                },
                Assets =
                {
                    LargeImage = _instance.largeImage,
                    LargeText = $"Anow v{Application.version}",
                    SmallImage = _instance.smallImage,
                    SmallText = ModLoader.ModStorage.ModCount > 0
                        ? $"Loaded mods: {ModLoader.ModStorage.ModCount}"
                        : "Not loaded mods"
                },
                Timestamps =
                {
                    Start = _timeStart
                },
                Instance = true
            };
            
            _activityManager.UpdateActivity(activity, result => {});
        }

        private void DiscordRun()
        {
            try
            {
                _instance._discord.RunCallbacks();
            }
            catch
            {
                _instance.Invoke(nameof(CreateClient), _instance.discordCheckRate);
            }
        }

        private static void OnDiscordStatusUpdated(bool enabled)
        {
            if (enabled)
            {
                _instance.InvokeRepeating(nameof(DiscordRun), 0, _instance.repeatRate);
            }
            else
            {
                _instance.CancelInvoke(nameof(DiscordRun));
                
                if (_instance._discord == null) return;
                
                _instance._discord.Dispose();
                _instance._discord = null;
            }
        }
#else
        private void Awake()
        {
            Destroy(gameObject);
        }
#endif
    }
}