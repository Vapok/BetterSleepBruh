using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using BetterSleepBruh.Configuration;
using BetterSleepBruh.Patches;
using UnityEngine;

namespace BetterSleepBruh.Components;

public class SleepTracker : MonoBehaviour
{
    public static SleepTracker Instance { get; private set; }
    public bool CanSleep { get; private set; }
    public bool Enabled = true;

    public static double CurrentExtraRate { get; internal set; }
    public static double TotalPartialSleepBoostSeconds { get; internal set; }
    public static bool HasSyncedBoostTotal { get; internal set; }
    public static int CurrentPlayerCount { get; internal set; }
    public static int CurrentSleepingCount { get; internal set; }
    public static bool AllPlayersSleeping => CurrentPlayerCount > 0 && CurrentSleepingCount >= CurrentPlayerCount;

    public static double LastPartialSleepExtraRate => CurrentExtraRate;

    public static void ResetSessionState()
    {
        CurrentExtraRate = 0.0;
        TotalPartialSleepBoostSeconds = 0.0;
        HasSyncedBoostTotal = false;
        CurrentPlayerCount = 0;
        CurrentSleepingCount = 0;
        WaterVolumePatches.ResetState();
    }

    private bool _lastCanSleep;
    private bool _pendingStopSleepAfterSkip;
    private int _lastBroadcastTotal = -1;
    private int _lastBroadcastSleeping = -1;
    private double _lastBroadcastExtraRate = -1.0;

    private static bool IsCharacterInBedForBoost(ZDO zdo)
    {
        return zdo != null && zdo.IsValid() && zdo.GetBool(ZDOVars.s_inBed);
    }

    public static void GetSleepOccupancyCounts(out int playerCount, out int playersSleeping)
    {
        playerCount = 0;
        playersSleeping = 0;
        ZNet znet = ZNet.instance;
        if (znet == null || ZDOMan.instance == null)
            return;

        try
        {
            List<ZDO> zdos = znet.GetAllCharacterZDOS();
            int realTotal = zdos != null ? zdos.Count : 0;
            playerCount = ConfigRegistry.GetEffectiveTotalPlayersForMod(realTotal);

            int realSleeping = 0;
            if (zdos != null)
            {
                for (int i = 0; i < zdos.Count; i++)
                {
                    ZDO z = zdos[i];
                    if (z != null && IsCharacterInBedForBoost(z))
                        realSleeping++;
                }
            }

            playersSleeping = ConfigRegistry.GetEffectiveSleepingPlayersForMod(realSleeping, playerCount);
        }
        catch (Exception)
        {
            playerCount = 0;
            playersSleeping = 0;
        }
    }

    private static double ComputeExtraRateForPartialBoost(int playerCount, int playersSleeping)
    {
        if (playerCount <= 1)
            return 0.0;
        if (playersSleeping <= 0 || playersSleeping >= playerCount)
            return 0.0;
        if (ConfigRegistry.BonusMultiplier == null || ConfigRegistry.BonusIncrementScale == null)
            return 0.0;
        double sleepFraction = playersSleeping / (double)(playerCount - 1);
        return ConfigRegistry.BonusMultiplier.Value * sleepFraction * ConfigRegistry.BonusIncrementScale.Value;
    }

    public static double GetNextMorningCapSeconds()
    {
        if (ZNet.instance == null || !ZNet.instance.IsServer() || EnvMan.instance == null)
            return double.PositiveInfinity;

        EnvMan env = EnvMan.instance;
        double timeSeconds = ZNet.instance.GetTimeSeconds();
        int currentDay = env.GetDay(timeSeconds);
        double todayMorning = env.GetMorningStartSec(currentDay);
        if (timeSeconds < todayMorning)
            return todayMorning;

        return env.GetMorningStartSec(currentDay + 1);
    }

    internal void HandleMorningReached()
    {
        if (ZNet.instance == null || !ZNet.instance.IsServer())
            return;

        CanSleep = false;
        CurrentExtraRate = 0.0;

        bool isTimeSkipping = EnvMan.instance != null && EnvMan.instance.IsTimeSkipping();
        if (isTimeSkipping)
        {
            if (_lastCanSleep)
            {
                _pendingStopSleepAfterSkip = true;
                _lastCanSleep = false;
            }
            return;
        }

        if (_lastCanSleep || _pendingStopSleepAfterSkip)
        {
            _lastCanSleep = false;
            _pendingStopSleepAfterSkip = false;
            if (ZRoutedRpc.instance != null)
            {
                ZRoutedRpc.instance.InvokeRoutedRPC(ZRoutedRpc.Everybody, "RPC_StopSleep");
            }
            _lastBroadcastTotal = -1;
            _lastBroadcastSleeping = -1;
            _lastBroadcastExtraRate = -1.0;
            SaveData();
        }
    }

    public static double ComputePartialSleepBoost()
    {
        return CurrentExtraRate;
    }

    private void Awake()
    {
        if (ZNet.instance == null || !ZNet.instance.IsServer())
        {
            Destroy(this);
            return;
        }

        Instance = this;
        LoadData();
        BetterSleepBruh.Log.Debug("[SERVER] SleepTracker Awakes.");
    }

    private float _lastRpcRecalcTime;

    private void Start()
    {
        BetterSleepBruh.Log.Debug("[SERVER] SleepTracker Start.");
        if (!ZNet.instance.IsServer())
            return;

        _lastCanSleep = EnvMan.instance != null && EnvManPatches.IsInSleepWindow(EnvMan.instance);
        if (ZRoutedRpc.instance != null)
        {
            ZRoutedRpc.instance.Register(nameof(NotifyBedOccupancyChanged), NotifyBedOccupancyChanged);
            ZRoutedRpc.instance.Register(nameof(RPC_RequestSleepingPlayerInfo), RPC_RequestSleepingPlayerInfo);
        }
        if (!HasSyncedBoostTotal)
            LoadData();
        InvokeRepeating(nameof(UpdateSleeping), 1f, 1f);
    }

    private static string GetSaveFilePath()
    {
        if (ZNet.instance == null)
            return null;

        string worldName = ZNet.instance.GetWorldName();
        if (string.IsNullOrEmpty(worldName))
            return null;

        string configDir = BepInEx.Paths.ConfigPath;
        return Path.Combine(configDir, $"BetterSleepBruh_Data_{worldName}.txt");
    }

    public static void SaveData()
    {
        string path = GetSaveFilePath();
        if (string.IsNullOrEmpty(path))
            return;

        try
        {
            File.WriteAllText(path, TotalPartialSleepBoostSeconds.ToString(CultureInfo.InvariantCulture));
        }
        catch (Exception ex)
        {
            BetterSleepBruh.Log.Warning($"Failed to save sleep boost data: {ex.Message}");
        }
    }

    public static void LoadData()
    {
        TotalPartialSleepBoostSeconds = 0.0;
        HasSyncedBoostTotal = true;

        string path = GetSaveFilePath();
        if (string.IsNullOrEmpty(path) || !File.Exists(path))
            return;

        try
        {
            string text = File.ReadAllText(path);
            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
            {
                TotalPartialSleepBoostSeconds = value;
            }
        }
        catch (Exception ex)
        {
            BetterSleepBruh.Log.Warning($"Failed to load sleep boost data: {ex.Message}");
        }
    }

    public void OnBedOccupancyChanged()
    {
        if (ZNet.instance == null || !ZNet.instance.IsServer())
            return;

        if (!Enabled)
            return;

        RecalculateOccupancy();
    }

    private void NotifyBedOccupancyChanged(long sender)
    {
        ZNet znet = ZNet.instance;
        if (znet == null || !znet.IsServer())
            return;
        
        if (!Enabled)
            return;

        if (sender != ZNet.GetUID() && znet.GetPeer(sender) == null)
            return;

        float now = Time.time;
        if (now - _lastRpcRecalcTime < 0.25f)
            return;

        _lastRpcRecalcTime = now;
        BetterSleepBruh.Log.Debug($"[SERVER] NotifyBedOccupancyChanged Heard from {sender}");
        RecalculateOccupancy();
    }

    private void RPC_RequestSleepingPlayerInfo(long sender)
    {
        ZNet znet = ZNet.instance;
        if (znet == null || !znet.IsServer())
            return;

        if (sender != ZNet.GetUID() && znet.GetPeer(sender) == null)
            return;

        if (ZRoutedRpc.instance != null)
        {
            if (CanSleep)
            {
                ZRoutedRpc.instance.InvokeRoutedRPC(sender, "RPC_StartSleep");
            }
            else
            {
                ZRoutedRpc.instance.InvokeRoutedRPC(sender, "RPC_StopSleep");
            }

            ZRoutedRpc.instance.InvokeRoutedRPC(sender,
                "RPC_SleepingPlayerInfo",
                CurrentPlayerCount,
                CurrentSleepingCount,
                CurrentExtraRate);

            ZRoutedRpc.instance.InvokeRoutedRPC(sender, "BSB_SyncSleepBoostTotal", TotalPartialSleepBoostSeconds);
        }
    }

    public void RecalculateOccupancy(bool forceBroadcast = false)
    {
        if (ZNet.instance == null || !ZNet.instance.IsServer())
        {
            CurrentPlayerCount = 0;
            CurrentSleepingCount = 0;
            CurrentExtraRate = 0.0;
            return;
        }

        GetSleepOccupancyCounts(out int playerCount, out int playersSleeping);
        CurrentPlayerCount = playerCount;
        CurrentSleepingCount = playersSleeping;

        bool canSleepNow = EnvMan.instance != null && EnvManPatches.IsInSleepWindow(EnvMan.instance);
        CurrentExtraRate = canSleepNow ? ComputeExtraRateForPartialBoost(playerCount, playersSleeping) : 0.0;

        bool stateChanged = forceBroadcast || 
                            playerCount != _lastBroadcastTotal || 
                            playersSleeping != _lastBroadcastSleeping || 
                            Math.Abs(CurrentExtraRate - _lastBroadcastExtraRate) > 0.001;

        if (stateChanged)
        {
            BroadcastSleepingInfoNow();
        }
    }

    private int _heartbeatCounter;

    private void UpdateSleeping()
    {
        if (ZNet.instance == null || !ZNet.instance.IsServer())
            return;

        CanSleep = EnvMan.instance != null && EnvManPatches.IsInSleepWindow(EnvMan.instance);

        if (CanSleep)
        {
            _heartbeatCounter++;
            bool forceHeartbeat = _heartbeatCounter >= 3;
            if (forceHeartbeat)
                _heartbeatCounter = 0;

            RecalculateOccupancy(forceBroadcast: forceHeartbeat);
        }
        else
        {
            RecalculateOccupancy();
        }

        if (CanSleep && !_lastCanSleep)
        {
            _pendingStopSleepAfterSkip = false;
            if (ZRoutedRpc.instance != null)
            {
                ZRoutedRpc.instance.InvokeRoutedRPC(ZRoutedRpc.Everybody, "RPC_StartSleep");
            }
            RecalculateOccupancy(forceBroadcast: true);
        }

        if (!CanSleep && (_lastCanSleep || _pendingStopSleepAfterSkip))
        {
            HandleMorningReached();
        }

        _lastCanSleep = CanSleep;
    }

    private void BroadcastSleepingInfoNow()
    {
        if (ZNet.instance == null || !ZNet.instance.IsServer())
            return;

        _lastBroadcastTotal = CurrentPlayerCount;
        _lastBroadcastSleeping = CurrentSleepingCount;
        _lastBroadcastExtraRate = CurrentExtraRate;

        if (ConfigRegistry.IsPlayerCountTestingActive)
            BetterSleepBruh.Log.Debug($"[BetterSleepBruh TESTING] broadcast total={CurrentPlayerCount} sleeping={CurrentSleepingCount} extraRate={CurrentExtraRate}");
        else
            BetterSleepBruh.Log.Debug($"[SERVER] Player Sleeping Info: Players on Server: {CurrentPlayerCount} Players Sleeping: {CurrentSleepingCount} Extra rate: {CurrentExtraRate}");

        if (ZRoutedRpc.instance != null)
        {
            ZRoutedRpc.instance.InvokeRoutedRPC(ZRoutedRpc.Everybody,
                "RPC_SleepingPlayerInfo",
                CurrentPlayerCount,
                CurrentSleepingCount,
                CurrentExtraRate);
        }
    }

    private void OnDestroy()
    {
        SaveData();
        if (Instance == this)
            Instance = null;
    }
}
