using BetterSleepBruh.Configuration;
using BetterSleepBruh.Patches;
using Jotunn.Managers;
using UnityEngine;

namespace BetterSleepBruh.Components;

public sealed class SleepClientSync : MonoBehaviour
{
    public static SleepClientSync Instance { get; private set; }

    private const float SyncRetryIntervalSeconds = 1f;

    private bool _rpcsRegistered;
    private float _syncRetryTimer;
    private SleepHudView _hudView;

    private void Awake()
    {
        if (GUIManager.IsHeadless() || (ZNet.instance != null && ZNet.instance.IsDedicated()))
        {
            Destroy(this);
            return;
        }

        Instance = this;
        RegisterRpcs();
    }

    private void Start()
    {
        RegisterRpcs();
        RequestInitialState();
    }

    private void Update()
    {
        if (!_rpcsRegistered)
            RegisterRpcs();

        if (ZNet.instance != null && !ZNet.instance.IsServer() && !SleepTracker.HasSyncedBoostTotal)
        {
            _syncRetryTimer += Time.unscaledDeltaTime;
            if (_syncRetryTimer >= SyncRetryIntervalSeconds)
            {
                _syncRetryTimer = 0f;
                RequestInitialState();
            }
        }
    }

    private void RegisterRpcs()
    {
        if (_rpcsRegistered || ZRoutedRpc.instance == null)
            return;

        BetterSleepBruh.Log.Debug("[CLIENT] Registering SleepClientSync RPCs");
        ZRoutedRpc.instance.Register<int, int, double>("RPC_SleepingPlayerInfo", RPC_SleepingPlayerInfo);
        ZRoutedRpc.instance.Register("RPC_StartSleep", RPC_StartSleep);
        ZRoutedRpc.instance.Register("RPC_StopSleep", RPC_StopSleep);
        ZRoutedRpc.instance.Register<double>("BSB_SyncSleepBoostTotal", RPC_SyncSleepBoostTotal);
        _rpcsRegistered = true;
    }

    internal void AttachHud(SleepHudView hudView)
    {
        _hudView = hudView;
        if (_hudView == null)
            return;

        if (SleepTracker.Instance != null)
        {
            if (SleepTracker.Instance.CanSleep)
            {
                _hudView.OnSleepingPlayerInfo(SleepTracker.CurrentPlayerCount, SleepTracker.CurrentSleepingCount);
            }
            else
            {
                _hudView.gameObject.SetActive(false);
            }
        }
        else if (SleepTracker.CurrentPlayerCount > 0)
        {
            _hudView.OnSleepingPlayerInfo(SleepTracker.CurrentPlayerCount, SleepTracker.CurrentSleepingCount);
        }
    }

    internal void RequestInitialState()
    {
        if (SleepTracker.Instance != null)
        {
            AttachHud(_hudView);
            return;
        }

        if (ZRoutedRpc.instance == null)
            return;

        long serverPeerId = ZRoutedRpc.instance.GetServerPeerID();
        if (serverPeerId != 0L)
        {
            _syncRetryTimer = 0f;
            ZRoutedRpc.instance.InvokeRoutedRPC(serverPeerId, "RPC_RequestSleepingPlayerInfo");
        }
    }

    private void RPC_SyncSleepBoostTotal(long sender, double totalBoost)
    {
        SleepTracker.TotalPartialSleepBoostSeconds = totalBoost;
        SleepTracker.HasSyncedBoostTotal = true;
    }

    private void RPC_SleepingPlayerInfo(long sender, int totalPlayers, int playersSleeping, double sleepBoost)
    {
        SleepTracker.CurrentExtraRate = sleepBoost;
        SleepTracker.CurrentPlayerCount = totalPlayers;
        SleepTracker.CurrentSleepingCount = playersSleeping;

        if (ConfigRegistry.IsPlayerCountTestingActive)
            BetterSleepBruh.Log.Debug($"[BetterSleepBruh TESTING] HUD total={totalPlayers} sleeping={playersSleeping} extraRate={sleepBoost}");
        else
        {
            BetterSleepBruh.Log.Debug($"[CLIENT] Total Players: {totalPlayers}");
            BetterSleepBruh.Log.Debug($"[CLIENT] Players Sleeping: {playersSleeping}");
            BetterSleepBruh.Log.Debug($"[CLIENT] Sleep Boost (extra rate × dt): {sleepBoost}");
        }

        if (_hudView != null)
        {
            _hudView.OnSleepingPlayerInfo(totalPlayers, playersSleeping);
        }
    }

    private void RPC_StartSleep(long sender)
    {
        if (_hudView != null && Player.m_localPlayer != null)
        {
            _hudView.OnStartSleep();
        }
    }

    private void RPC_StopSleep(long sender)
    {
        SleepTracker.CurrentExtraRate = 0.0;

        if (Player.m_localPlayer != null)
        {
            BetterSleepBruh.Log.Debug("[CLIENT] Stop Sleep");

            if (EnvMan.instance == null || !EnvMan.instance.IsTimeSkipping())
            {
                Player player = Player.m_localPlayer;
                if (player != null)
                {
                    player.SetSleeping(false);
                    if (player.InBed())
                    {
                        player.AttachStop();
                    }
                    player.m_wakeupTime = ZNet.instance != null ? ZNet.instance.GetTimeSeconds() : 0.0;
                }
            }
        }

        if (_hudView != null)
        {
            _hudView.OnStopSleep();
        }
    }

    private void OnDestroy()
    {
        _hudView = null;
        if (Instance == this)
            Instance = null;
    }
}
