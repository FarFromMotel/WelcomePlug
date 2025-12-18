using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes;
using CounterStrikeSharp.API.Core.Attributes.Registration;
using CounterStrikeSharp.API.Modules.Timers;

namespace WelcomePlugin;

[MinimumApiVersion(80)]
public class WelcomePlugin : BasePlugin
{
    public override string ModuleName => "2kWarm Welcome";
    public override string ModuleVersion => "1.1.5";
    public override string ModuleAuthor => "panasyuk + ChatGPT";
    public override string ModuleDescription => "Welcome (delayed, private) + hide joined team";

    private const string D = "\x01";              // default
    private const string P = "\x07";   // purple (фиолетовый)

    public override void Load(bool hotReload)
    {
        RegisterEventHandler<EventPlayerConnectFull>(OnPlayerConnectFull);
        RegisterEventHandler<EventPlayerTeam>(OnPlayerTeam, HookMode.Pre);
    }

    private HookResult OnPlayerConnectFull(EventPlayerConnectFull @event, GameEventInfo info)
    {
        var player = @event.Userid;
        if (player == null || !player.IsValid || player.IsBot || player.IsHLTV)
            return HookResult.Continue;

        AddTimer(1.5f, () =>
        {
            if (player == null || !player.IsValid || player.IsBot || player.IsHLTV)
                return;

            SendWelcome(player);
        }, TimerFlags.STOP_ON_MAPCHANGE);

        return HookResult.Continue;
    }

    private HookResult OnPlayerTeam(EventPlayerTeam @event, GameEventInfo info)
    {
        var player = @event.Userid;
        if (player == null || !player.IsValid || player.IsBot || player.IsHLTV)
            return HookResult.Continue;

        // Убираем "присоединился к..." при заходе
        info.DontBroadcast = true;
        @event.Silent = true;

        return HookResult.Changed;
    }

    private void SendWelcome(CCSPlayerController player)
    {
        const string Prefix = "• ";

        player.PrintToChat($"{D}Добро пожаловать на {P}2kWarm{D} — {P}DM{D}");
        player.PrintToChat(" ");

        player.PrintToChat($"{D}Команды:");
        player.PrintToChat($"{D}{Prefix}{P}!help{D} — список основных команд");
        player.PrintToChat($"{D}{Prefix}{P}!ticket{D} — пожаловаться на игрока");
        player.PrintToChat($"{D}{Prefix}{P}!guns{D} — выбор оружия ({P}!guns [cs_guns]{D})");
        player.PrintToChat($"{D}{Prefix}{P}!hitsounds{D} — режим HitSound");
        player.PrintToChat($"{D}{Prefix}{P}!quake{D} — Quake эффекты");
        player.PrintToChat($"{D}{Prefix}{P}!volume{D} — громкость звука");
        player.PrintToChat($"{D}{Prefix}{P}!fade{D} — подсветка при убийстве");
        player.PrintToChat($"{D}{Prefix}{P}!hs{D} — только хедшоты");
        player.PrintToChat($"{D}{Prefix}{P}!rs{D} — сброс счёта");

        player.PrintToChat(" ");

        player.PrintToChat($"{D}Пробный доступ: {P}LITE{D} подписка");
        player.PrintToChat($"{D}Плюсы: {P}SKINCHANGER{D}, {P}резервный слот{D}, {P}без рекламы{D} и др.");
        player.PrintToChat($"{D}Активировать: {P}!viptest{D}");
    }
}
