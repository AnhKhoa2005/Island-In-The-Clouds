public enum PoolType
{
    None = 0,
    GhostObject = 1,
    GoldHuntingTower = 2,
    TowerItem = 3,
    SmokeBuildTower = 4,
    NotifyUI = 5,
    SiegeTower = 6,
    FlameTower = 7,
    PoisonTower = 8,
    FrostTower = 9,
    FirstStrikeTower = 10,
    Bullet = 11,
    PurplePopper = 12,
    Popup = 13,
    BombardmentEffect = 14,
    FrostSlowEffect = 15,
    BurningShotEffect = 16,
    FirstStrikeEffect = 17,
    VenomStackEffect = 18,
    Hellclaw = 19,
    Migo = 20,
    Tusk = 21,
    Wobble = 22,
}

public enum GameEvent
{
    None = 0,
    OnLoadingComplete = 1,
    OnCloseBuildMenu = 2,
    OnBuyTower = 3,
    OnSellTower = 4,
    OnCloseTowerActionMenu = 5,
    OnBuildTower = 6,
    OnDestroyTower = 7,
    OnOpenDetailMenu = 8,
    OnCloseDetailMenu = 9,
    OnOpenUpgradeMenu = 10,
    OnUpgradeDamage = 11,
    OnUpgradeFireRate = 12,
    OnUpgradeRange = 13,
    OnUpgradeCriticalChance = 14,
    OnUpgradeCriticalDamage = 15,
    OnUpgradeArmorPiercing = 16,
    OnUpdateDamageLevel = 17,
    OnUpdateFireRateLevel = 18,
    OnUpdateRangeLevel = 19,
    OnUpdateCriticalChanceLevel = 20,
    OnUpdateCriticalDamageLevel = 21,
    OnUpdateArmorPiercingLevel = 22,
    OnUpdateCoin = 23,
    OnCloseUpgradeMenu = 24,
    OnUpdatePhase = 25,
}

public enum MenuType
{
    None = 0,
    MainMenu = 1,
    HUDMenu = 2,
    PauseMenu = 3,
    SettingMenu = 4,
    UpgradeMenu = 5,
    BuildMenu = 6,
    TowerActionMenu = 7,
    DetailMenu = 8,
    LoadingMenu = 9,
    ChangePhaseMenu = 10,
    ResultMenu = 11,
    LevelSelectionMenu = 12,
}

public enum DamageType
{
    Critical,
    Normal,
    Heavy,
    Burn,
}

public enum SoundType
{
    MusicBG_1 = 0,
    ButtonClick = 1,
    Coin = 2,
    Lose = 3,
    Win = 4,
    Fire = 5,
    Upgrade = 6,
    Warning = 7,
    NotifyChangePhase = 8,
    BuildTower = 9,
    Explosion = 10,
    MainBaseHit = 11,
    Bombardment = 12,
}