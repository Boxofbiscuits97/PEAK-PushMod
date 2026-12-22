using System;
using System.IO;
using BepInEx;
using BepInEx.Configuration;
using UnityEngine;

namespace PushMod;

public class ConfigurationHandler {

    private ConfigEntry<KeyCode> _configPushKey;
    private ConfigEntry<KeyCode> _configSelfPushKey;
    private ConfigEntry<bool> _configcanCharge;

    public KeyCode SelfPushKey => _configSelfPushKey.Value;
    public KeyCode PushKey => _configPushKey.Value;
    public bool CanCharge => _configcanCharge.Value;

    public ConfigurationHandler(Plugin instance) {
        Plugin.Log.LogInfo("PushMod ConfigurationHandler initialising");
        bool chinese = Application.systemLanguage == SystemLanguage.ChineseSimplified;
        _configPushKey = instance.Config.Bind(
            section: "Push Settings",
            key: "PushKey",
            defaultValue: KeyCode.F,
            description: chinese
                ? "推动其他玩家的按键，例如 F、E 或 G。"
                : "The keyboard key used to push. Example: F, E, G, etc."
        );
        _configSelfPushKey = instance.Config.Bind(
            section: "Push Settings",
            key: "SelfPushKey",
            defaultValue: KeyCode.G,
            description: chinese
                ? "推动自己的按键，例如 F、E 或 G。"
                : "The keyboard key used to push yourself. Example: F, E, G, etc."
        );
        _configcanCharge = instance.Config.Bind(
            section: "Push Settings",
            key: "CanCharge",
            defaultValue: true,
            description: chinese
                ? "是否允许按住按键蓄力后再推。"
                : "The setting includes charging force when pushed"
        );

        Plugin.Log.LogInfo("PushMod Configuration loaded:");
        Plugin.Log.LogInfo($"  PushKey: {PushKey}");
        Plugin.Log.LogInfo($"  CanCharge: {CanCharge}");

        Plugin.Log.LogInfo("PushMod ConfigurationHandler initialised");
    }
}
