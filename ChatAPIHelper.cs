using Oxide.Core;
using Newtonsoft.Json;
using UnityEngine;
using System;

using ConVar;

namespace Oxide.Plugins
{
    [Info("ChatAPIHelper", "zhuhlia", "1.2.0")]
    [Description("simple chat API helper / reply system")]
    public class ChatAPIHelper : RustPlugin
    {
        #region cfg
        private ConfigData cfg => configData ??= new ConfigData();
        private ConfigData configData;
        class ConfigData
        {
            [JsonProperty(PropertyName = "SteamID64/GroupID64 аватарки")]
            public string _avatarid_ = "0";
            [JsonProperty(PropertyName = "Префикс перед сообщением")]
            public string _prefix_ = "[Top server]";
        }

        private bool LoadConfigVariables()
        {
            try
            {
                configData = Config.ReadObject<ConfigData>();
                if (configData == null)
                {
                    Puts("Config file is empty or invalid. Creating new config.");
                    configData = new ConfigData();
                    SaveConfig(configData);
                    return false;
                }

                return true;
            }
            catch (JsonException ex)
            {
                Puts($"Config file is corrupted: {ex.Message}. Creating new config.");
                configData = new ConfigData();
                SaveConfig(configData);
                return false;
            }
        }

        protected override void LoadDefaultConfig()
        {
            Puts("Creating new config file..");
            configData = new ConfigData();
            SaveConfig(configData);
        }

        void SaveConfig(ConfigData config)
        {
            Config.WriteObject(config, true);
        }

        private void Init()
        {
            if (!LoadConfigVariables())
            {
                PrintError("Config file issue detected. Please delete file, or check syntax and fix.");
                return;
            }
        }

        #endregion
        #region api funcs

        void API_ReplyMessage(BasePlayer player, string Message, bool prefix = true, bool soundfx = false)
        {
            // Example:
            // Interface.CallHook("API_ReplyMessage", player, "text text text", true, false);

            if (!CanSend(player)) return;
            if (soundfx) PlaySoundFX(player);
            
            string f_ = prefix ? $"{cfg._prefix_}{Message}" : Message;
            player.Command("chat.add", (int)Chat.ChatChannel.Global, cfg._avatarid_, f_);
        }

        void API_ReplyNoPerm(BasePlayer player) // example - Interface.CallHook("API_ReplyNoPerm", player);
        {
            if (!CanSend(player)) return;
            player.Command("chat.add", (int)Chat.ChatChannel.Global, cfg._avatarid_, $"{cfg._prefix_}You can't use it.");
        }

        void API_GameTIPS_Reply(BasePlayer player, string Message, int type = 1, bool soundfx = true)
        {
            // Example:
            // Interface.CallHook("API_GameTIPS_Reply", player, "Плагин работает!", 2, true); - Обычный "info" toast
            // Interface.CallHook("API_GameTIPS_Reply", player, "У вас нет прав!", 1, true); - Типо "error" toast
            //
            // type разбор: 1 - error, 2 - info (долгий), 3 info (короткий)
            //

            if (!CanSend(player)) return;
            if (soundfx) PlaySoundFX(player);
            
            player.Command("gametip.showtoast", type, Message, 1);
        }
        #endregion
        #region helpers
        private void PlaySoundFX(BasePlayer player)
        {
            Effect effect = new Effect("assets/bundled/prefabs/fx/notice/item.select.fx.prefab", player, 0, new Vector3(), new Vector3());
            EffectNetwork.Send(effect, player.Connection);
        }

        private bool CanSend(BasePlayer p) =>
            p != null && p.net != null && p.net.connection != null;

        #endregion
    }
}
