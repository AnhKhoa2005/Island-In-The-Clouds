# GAME DESIGN DOCUMENT (GDD) - TOWER DEFENSE GAME

## 1. TỔNG QUAN GAME (GAME OVERVIEW)

### 1.1. Thể loại (Genre)

- Tower Defense

### 1.2. Mô tả ngắn gọn (Short Description)

Game Tower Defense nơi người chơi phòng thủ căn cứ chính (Main Base) bằng cách xây dựng và nâng cấp các tháp để tiêu diệt làn sóng quái vật. Game có hệ thống phase (giai đoạn), với độ khó tăng dần qua từng phase.

### 1.3. Mục tiêu chính (Core Objective)

- **Win Condition**: Tiêu diệt tất cả quái vật qua tất cả các phase mà Main Base vẫn còn máu (health > 0)
- **Lose Condition**: Main Base bị phá hủy (health = 0)

---

## 2. CORE GAMEPLAY MECHANICS

### 2.1. Hệ thống Tài nguyên (Resource System)

#### 2.1.1. Coin (Đồng xu)

- **Starting Coin**: Mỗi map có số coin khởi đầu khác nhau (được định nghĩa trong MapData)
- **Kiếm Coin**:
  - Tiêu diệt enemy → nhận coin reward (được định nghĩa trong EnemyData)
  - Tower có skill "Bounty Hunter" → nhận 2x coin khi tiêu diệt enemy
- **Tiêu Coin**:
  - Mua tower: Mỗi tower có giá khác nhau
  - Nâng cấp tower stats: Mỗi stat có giá nâng cấp riêng
- **Bán Tower**:
  - Nhận lại 50% giá trị ban đầu của tower

---

### 2.2. Hệ thống Tower (Tower System)

#### 2.2.1. Danh sách Tower Types

Game có **6 loại tower**:

1. **First Strike Tower** (PoolType.FirstStrikeTower)
2. **Flame Tower** (PoolType.FlameTower)
3. **Frost Tower** (PoolType.FrostTower)
4. **Poison Tower** (PoolType.PoisonTower)
5. **Siege Tower** (PoolType.SiegeTower)
6. **Gold Hunting Tower** (PoolType.GoldHuntingTower)

#### 2.2.2. Tower Data Structure

Mỗi tower có các thuộc tính:

- **id**: ID định danh
- **towerName**: Tên tower
- **icon**: Icon hiển thị UI
- **poolType**: Loại pool để spawn
- **price**: Giá mua tower
- **towerStats**: Thống kê chiến đấu (xem 2.2.3)
- **towerSkill**: Kỹ năng đặc biệt (xem 2.3)

#### 2.2.3. Tower Stats (Thống kê Tower)

Mỗi tower có **6 loại stats** có thể nâng cấp:

##### A. Damage Stat (Sát thương)

- **damage**: Sát thương gốc (range: 1-40, default ~15)
- **damagePerLevel**: Sát thương tăng mỗi level (range: 1-15, default ~8)
- **priceUpgrade**: Giá nâng cấp (range: 50-80)
- **level**: Level hiện tại (bắt đầu từ 1)
- **maxLevel**: Level tối đa (range: 5-7)

##### B. Fire Rate Stat (Tốc độ bắn)

- **fireRate**: Số lần bắn/giây (range: 0.4-1.0)
- **fireRatePerLevel**: Tốc độ tăng mỗi level (range: 0.15-0.3)
- **priceUpgrade**: Giá nâng cấp (range: 70-120)
- **level**: Level hiện tại
- **maxLevel**: Level tối đa (range: 5-7, default 6)

##### C. Range Stat (Tầm bắn)

- **range**: Bán kính tầm bắn (range: 2-5, default ~4)
- **rangePerLevel**: Tầm bắn tăng mỗi level (range: 0.1-1.0, default ~0.3)
- **priceUpgrade**: Giá nâng cấp (range: 40-60)
- **level**: Level hiện tại
- **maxLevel**: Level tối đa (range: 4-5)

##### D. Critical Chance Stat (Tỷ lệ chí mạng)

- **criticalChance**: Tỷ lệ chí mạng (range: 0.03-0.05 = 3%-5%)
- **criticalChancePerLevel**: Tăng mỗi level (range: 0.03-0.05)
- **priceUpgrade**: Giá nâng cấp (range: 100-150)
- **level**: Level hiện tại
- **maxLevel**: Level tối đa (range: 5-10)

##### E. Critical Damage Stat (Sát thương chí mạng)

- **criticalDamage**: Hệ số nhân damage khi chí mạng (range: 1.2-1.5x, default 1.5x)
- **criticalDamagePerLevel**: Tăng mỗi level (range: 0.2-0.3)
- **priceUpgrade**: Giá nâng cấp (range: 120-180)
- **level**: Level hiện tại
- **maxLevel**: Level tối đa (range: 4-6)

##### F. Armor Piercing Stat (Xuyên giáp)

- **armorPiercing**: Tỷ lệ xuyên giáp (range: 0-1.0 = 0%-100%)
- **armorPiercingPerLevel**: Tăng mỗi level (range: 0.05-0.1)
- **priceUpgrade**: Giá nâng cấp (range: 90-140)
- **level**: Level hiện tại
- **maxLevel**: Level tối đa (range: 6-7)

#### 2.2.4. Tower Behavior (Hành vi Tower)

##### Warmup Phase

- Sau khi xây tower, có **warmup time** (default 0.5s) trước khi hoạt động

##### Target Detection

- Tower quét liên tục trong phạm vi **range** để tìm enemy
- Sử dụng `Physics.OverlapSphere` để phát hiện enemy có tag "Enemy"

##### Target Selection

- **First In First Out (FIFO)**: Bắn enemy vào range đầu tiên theo thứ tự
- Lưu danh sách target trong **targetList**
- Tự động loại bỏ target ra khỏi range hoặc đã chết

##### Fire Sequence

1. Phát hiện target đầu tiên
2. **Prepare Fire** (default 0.5s): Xoay đầu tower về phía target
3. **Fire**: Spawn bullet từ FirePoint
4. Lặp lại bắn với tốc độ = `1 / fireRate` (giây)
5. Dừng bắn khi:
   - Target chết
   - Target ra khỏi range
   - Không còn target nào

##### Rotation

- Head của tower **tự động xoay** về phía target hiện tại
- Rotation speed: **20** (có thể tùy chỉnh trong code)

---

### 2.3. Hệ thống Tower Skill (Kỹ năng tháp)

Mỗi tower có **1 skill duy nhất**. Game có **6 loại skill**:

#### 2.3.1. First Strike

- **Loại**: Damage Modifier
- **Mô tả**: Phát bắn đầu tiên vào mỗi enemy mới gây sát thương cao hơn
- **Cơ chế**:
  - Khi bắn enemy mới (khác với enemy trước đó):
    - Damage x `damageMultiplier` (range: 1-10)
    - DamageType = **Heavy**
    - Spawn visual effect (FirstStrikeEffect)
    - Camera shake
    - Play sound explosion
  - Phát bắn tiếp theo vào cùng enemy: damage bình thường
- **Tower sử dụng**: First Strike Tower

#### 2.3.2. Burning Shot

- **Loại**: Damage Over Time (DoT)
- **Mô tả**: Gây sát thương cháy liên tục theo thời gian
- **Cơ chế**:
  - Có cooldown giữa các lần kích hoạt
  - Khi hit enemy:
    - Apply burning effect lên enemy
    - Spawn visual effect (BurningShotEffect) follow enemy
    - Gây damage = `tower.damage * burnDamagePercent` mỗi `burnInterval` giây
    - Kéo dài `burnDuration` giây
    - DamageType = **Burn**
  - Burning effect stack được (nếu cooldown hết và bắn lại)
- **Parameters**:
  - `burnDamagePercent`: 0-1.0 (ví dụ: 0.3 = 30% damage tower)
  - `burnDuration`: Thời gian cháy (giây)
  - `burnInterval`: Khoảng thời gian giữa mỗi lần nhận damage (giây)
- **Tower sử dụng**: Flame Tower

#### 2.3.3. Frost Slow

- **Loại**: Crowd Control (CC)
- **Mô tả**: Làm chậm tốc độ di chuyển của enemy
- **Cơ chế**:
  - Có cooldown giữa các lần kích hoạt
  - Khi hit enemy:
    - Giảm move speed của enemy: `newSpeed = currentSpeed * (1 - slowPercent)`
    - Spawn visual effect (FrostSlowEffect) follow enemy
    - Effect kéo dài `slowDuration` giây
    - Sau đó enemy hồi phục tốc độ ban đầu
- **Parameters**:
  - `slowPercent`: 0-1.0 (ví dụ: 0.5 = giảm 50% tốc độ)
  - `slowDuration`: Thời gian slow (giây)
- **Tower sử dụng**: Frost Tower

#### 2.3.4. Venom Stack

- **Loại**: Stacking Damage
- **Mô tả**: Mỗi lần bắn vào cùng 1 enemy, damage tăng dần
- **Cơ chế**:
  - **Stack counter**: Đếm số lần bắn vào cùng enemy
  - Mỗi lần bắn:
    - Damage increase = `damage * damagePercentPerStack * stackCount`
    - Stack tăng lên 1 (tối đa `maxStack`)
  - Khi chuyển sang enemy mới:
    - Reset stack về 0
    - Spawn visual effect mới (VenomStackEffect) follow enemy mới
- **Parameters**:
  - `damagePercentPerStack`: 0-1.0 (damage tăng mỗi stack)
  - `maxStack`: Số stack tối đa
- **Ví dụ**:
  - Base damage = 100, damagePercentPerStack = 0.2, maxStack = 5
  - Shot 1: 100 damage
  - Shot 2: 100 + (100 _ 0.2 _ 1) = 120 damage
  - Shot 3: 100 + (100 _ 0.2 _ 2) = 140 damage
  - Shot 4: 100 + (100 _ 0.2 _ 3) = 160 damage
  - Shot 5+: 100 + (100 _ 0.2 _ 5) = 200 damage (max)
- **Tower sử dụng**: Poison Tower

#### 2.3.5. Bombardment

- **Loại**: Area of Effect (AoE)
- **Mô tả**: Sau một số phát bắn, tạo vùng nổ gây damage lớn
- **Cơ chế**:
  - Đếm số lần bắn trúng enemy
  - Khi đủ `shotNumber` lần:
    - Spawn BombardmentEffect tại vị trí enemy
    - Gây damage = `tower.damage * damageMultiplier` cho tất cả enemy trong vùng nổ
    - DamageType = **Heavy**
    - Camera shake
    - Play sound bombardment
    - Reset counter về 0
  - BombardmentEffect:
    - Có collider active trong `disableColliderDelay` giây đầu
    - Sau đó disable collider
    - Tồn tại `totalDuration` giây rồi despawn
- **Parameters**:
  - `shotNumber`: Số phát bắn cần để kích hoạt
  - `damageMultiplier`: Hệ số nhân damage (range: 1-10)
- **Tower sử dụng**: Siege Tower

#### 2.3.6. Bounty Hunter

- **Loại**: Economy Bonus
- **Mô tả**: Nhận thêm coin khi tiêu diệt enemy
- **Cơ chế**:
  - Khi enemy chết bởi tower này:
    - Thêm coin = `enemy.coinReward` (gấp đôi total coin reward)
    - Show coin popup tại vị trí enemy
- **Tower sử dụng**: Gold Hunting Tower

---

### 2.4. Hệ thống Combat (Chiến đấu)

#### 2.4.1. Bullet (Đạn)

- **Behavior**:
  - Spawn từ FirePoint của tower
  - Bay về phía target với tốc độ cố định (default 10)
  - Tự động theo dõi vị trí target
  - Khi trúng target:
    - Tính damage
    - Gọi skill effect của tower
    - Despawn bullet
  - Tự động despawn nếu target chết trước khi trúng

#### 2.4.2. Damage Calculation (Công thức tính sát thương)

##### Bước 1: Armor Reduction (Giảm giáp)

```
effectiveArmor = enemy.armor * (1 - tower.armorPiercing)
damage = tower.damage * (100 / (100 + effectiveArmor))
damage = max(1, damage)  // Tối thiểu 1 damage
```

##### Bước 2: Critical Hit (Chí mạng)

```
if (Random.value <= tower.criticalChance):
    damage = damage * tower.criticalDamage
    damageType = Critical
```

##### Bước 3: Skill Modifier

- Skill có thể modify damage thông qua hàm `ModifyDamage()`
- Ví dụ: FirstStrike, VenomStack, Bombardment

##### Damage Types

1. **Normal**: Damage thường
2. **Critical**: Damage chí mạng (màu đỏ, text lớn hơn)
3. **Heavy**: Damage nặng từ skill (màu cam, text rất lớn)
4. **Burn**: Damage từ burning effect (màu cam, text nhỏ)

#### 2.4.3. Damage Popup

- Hiển thị số damage tại vị trí enemy
- Màu sắc và kích thước text khác nhau theo damage type:
  - **Normal**: Trắng, size 65
  - **Critical**: Đỏ + "Chí Mạng!", size 75
  - **Heavy**: Cam + "Bùng!!!", size 85
  - **Burn**: Cam + "Đốt!", size 50

---

### 2.5. Hệ thống Enemy (Quái vật)

#### 2.5.1. Danh sách Enemy Types

Game có **5 loại enemy**:

1. **Migo** (PoolType.Migo)
2. **Wobble** (PoolType.Wobble)
3. **Hellclaw** (PoolType.Hellclaw)
4. **Purple Popper** (PoolType.PurplePopper)
5. **Tusk** (PoolType.Tusk)

#### 2.5.2. Enemy Data Structure

Mỗi enemy có:

- **id**: ID định danh
- **enemyName**: Tên enemy
- **poolType**: Loại pool để spawn
- **coinReward**: Số coin nhận khi tiêu diệt
- **enemyStats**: Thống kê chiến đấu (xem 2.5.3)

#### 2.5.3. Enemy Stats

- **maxHealth**: Máu tối đa
- **baseMoveSpeed**: Tốc độ di chuyển cơ bản
- **damage**: Sát thương gây cho Main Base
- **armor**: Giáp (giảm damage nhận vào)

#### 2.5.4. Enemy Behavior

##### Movement

- Sử dụng **NavMeshAgent** để di chuyển
- Di chuyển theo đường đi từ spawn point → Main Base
- Tốc độ di chuyển ảnh hưởng animation speed

##### Combat

- Khi chạm vào Main Base (OnTriggerEnter):
  - Gây damage cho Main Base
  - Tự huỷ (despawn)

##### Take Damage

- Nhận damage từ bullet/skill
- Hiển thị hit feedback (animation/effect)
- Show damage popup
- Khi health = 0:
  - Chuyển sang state Die
  - Thêm coin reward cho player
  - Spawn coin popup
  - Gọi skill OnKill của tower
  - Sau `destroyDelay` giây → despawn

##### Status Effects

Enemy có thể bị áp dụng các hiệu ứng:

1. **Burning**:
   - Nhận damage liên tục
   - Visual: Lửa bay xung quanh
2. **Frost Slow**:
   - Giảm move speed
   - Visual: Hiệu ứng băng giá
3. **Venom Stack**:
   - Nhận damage tăng dần
   - Visual: Hiệu ứng độc màu tím/xanh

#### 2.5.5. Enemy Points (Điểm đính kèm)

Mỗi enemy có 3 điểm để spawn effect:

- **HeadPoint**: Đầu enemy
- **MidPoint**: Giữa enemy (dùng cho burning, first strike effect)
- **FootPoint**: Chân enemy (dùng cho venom, frost effect, bombardment)

---

### 2.6. Hệ thống Phase (Giai đoạn)

#### 2.6.1. Phase Structure

Mỗi phase có:

##### Phase Info

- **phaseNumber**: Số thứ tự phase (1, 2, 3...)
- **duration**: Thời gian spawn enemy (giây)
- **spawnInterval**: Khoảng thời gian giữa mỗi lần spawn (Vector2: min-max giây)

##### Enemy Spawn List

- **enemies**: Danh sách enemy có thể spawn trong phase này
- Mỗi enemy có:
  - **enemyData**: Loại enemy
  - **weight**: Trọng số xuất hiện (càng cao càng dễ spawn)

##### Stat Increase Per Phase

Các multiplier tăng stats enemy theo phase:

- **healthIncreasePercentage**: 0-5.0 (0% - 500%)
- **moveSpeedIncreasePercentage**: 0-5.0
- **damageIncreasePercentage**: 0-5.0
- **armorIncreasePercentage**: 0-5.0

**Công thức**:

```
modifiedHealth = baseHealth * (1 + healthIncreasePercentage)
modifiedSpeed = baseSpeed * (1 + moveSpeedIncreasePercentage)
modifiedDamage = baseDamage * (1 + damageIncreasePercentage)
modifiedArmor = baseArmor * (1 + armorIncreasePercentage)
```

#### 2.6.2. Phase Flow

##### Phase Preparation

1. Hiển thị UI thông báo phase mới
2. Play sound "NotifyChangePhase"
3. Chờ `timeBetweenPhases` giây (định nghĩa trong MapData)
4. Player có thể xây/nâng cấp tower trong thời gian này
5. Chuyển về HUD menu và bắt đầu spawn

##### Phase Execution

1. **Start Phase**:
   - Disable build mode
   - Play background music
   - Bắt đầu đếm thời gian (phaseTimer)

2. **Spawn Loop**:
   - Spawn enemy ngẫu nhiên từ danh sách
   - Chọn spawn point ngẫu nhiên
   - Apply stat modifiers theo phase
   - Chờ random interval time
   - Lặp lại cho đến khi `phaseTimer >= phase.duration`

3. **Wait for Clear**:
   - Sau khi hết thời gian spawn, chờ tất cả enemy chết
   - Kiểm tra liên tục `enemySpawnedList.Count`

4. **Phase Complete**:
   - Nếu còn phase tiếp theo → ChangePhase()
   - Nếu là phase cuối:
     - Kiểm tra Main Base health
     - health > 0 → **WIN**
     - health = 0 → **LOSE**

#### 2.6.3. Enemy Weight System (Hệ thống trọng số)

- Mỗi enemy có weight trong phase
- **Công thức spawn**:

  ```
  totalWeight = sum(all enemy weights)
  randomValue = Random(0, totalWeight)

  for each enemy:
      randomValue -= enemy.weight
      if randomValue < 0:
          spawn this enemy
          break
  ```

- **Ví dụ**:
  - Migo (weight: 10)
  - Wobble (weight: 5)
  - Hellclaw (weight: 3)
  - Total = 18
  - Migo có ~55.6% cơ hội spawn
  - Wobble có ~27.8% cơ hội spawn
  - Hellclaw có ~16.7% cơ hội spawn

---

### 2.7. Hệ thống Building (Xây dựng Tower)

#### 2.7.1. Build Nodes

- Mỗi map có số lượng **Build Nodes** cố định (vị trí có thể xây tower)
- Mỗi node có:
  - **UDID**: ID duy nhất
  - **node**: GameObject của node
  - **isBuilt**: Đã xây hay chưa
  - **poolType**: Loại tower đang xây (None nếu trống)
  - **towerObject**: Reference đến tower GameObject

#### 2.7.2. Build Mode States

Game có **5 build mode states**:

1. **None**: Không thể tương tác (trong cutscene, menu, v.v.)
2. **Normal**: Có thể click vào tower đã xây để mở menu upgrade/sell
3. **Build**: Đang trong chế độ xây tower (sau khi chọn tower từ build menu)
4. **PrepareBuild**: Đã chọn vị trí, hiển thị ghost tower và confirm UI
5. **Upgrade**: Đang trong menu upgrade tower

#### 2.7.3. Build Flow

##### Step 1: Open Build Menu

- Player click nút mở Build Menu
- Hiển thị danh sách towers có thể mua
- Mỗi tower item hiển thị:
  - Icon, tên, giá
  - Detail stats (khi click Detail)

##### Step 2: Select Tower to Build

- Player chọn tower từ menu
- Check đủ coin không:
  - Không đủ → Show notify "Không đủ xu để xây tháp" (màu đỏ), play warning sound
  - Đủ → Chuyển sang Build Mode (state = Build)

##### Step 3: Select Build Location

- Player click vào build node
- Validate:
  - Phải click đúng build node
  - Node chưa có tower
  - Không click vào UI
- Invalid → Show notify "Hãy chọn đúng vị trí để xây", về Normal Mode
- Valid → Chuyển sang PrepareBuild Mode

##### Step 4: Prepare Build

- Spawn **Ghost Tower** (preview) tại vị trí node
- Hiển thị Build Menu với:
  - Nút "Xây" (Build)
  - Nút "Huỷ" (Cancel)
- Disable build mode (không thể click chỗ khác)

##### Step 5: Confirm Build

- Player click "Xây":
  - Trừ coin
  - Despawn ghost tower
  - Spawn tower thật từ object pool
  - Init tower với TowerData và UDID
  - Spawn smoke effect
  - Update build node (isBuilt = true)
  - Play sound "BuildTower"
  - Show notify "Xây tháp thành công"
  - Về Normal Mode

- Player click "Huỷ":
  - Despawn ghost tower
  - Về Normal Mode

#### 2.7.4. Ghost Tower System

- **Ghost Object**: Preview trong suốt của tower
- Spawn tại vị trí node khi PrepareBuild
- Dùng riêng poolType: **PoolType.GhostObject**
- Despawn khi confirm build hoặc cancel

---

### 2.8. Hệ thống Upgrade (Nâng cấp Tower)

#### 2.8.1. Access Upgrade Menu

- Player click vào tower đã xây trong Normal Mode
- Mở **Tower Action Menu** với các option:
  - **Nâng cấp** (Upgrade) → Mở Upgrade Menu
  - **Bán** (Sell) → Sell tower
  - **Chi tiết** (Detail) → Hiển thị toàn bộ stats và skill description

#### 2.8.2. Upgrade Menu

Hiển thị **6 stats** có thể nâng cấp:

1. Damage
2. Fire Rate
3. Range
4. Critical Chance
5. Critical Damage
6. Armor Piercing

Mỗi stat hiển thị:

- Tên stat
- Giá trị hiện tại
- Level hiện tại / Max Level
- Giá nâng cấp
- Nút "Nâng cấp" (Upgrade button)

#### 2.8.3. Upgrade Flow

##### Player click "Nâng cấp" một stat:

1. **Validation**:
   - Check level < maxLevel:
     - Đã max → Show notify "Đã đạt cấp tối đa", play warning sound
   - Check đủ coin:
     - Không đủ → Show notify "Không đủ xu để nâng cấp", play warning sound
2. **Apply Upgrade**:
   - Trừ coin
   - Tăng stat theo `statPerLevel`
   - Tăng level lên 1
   - Play sound "Upgrade"
   - Update UI hiển thị stats mới

3. **Upgrade Functions** (từ TowerStats):
   ```
   UpgradeDamage(): damage += damagePerLevel, level++
   UpgradeFireRate(): fireRate += fireRatePerLevel, level++
   UpgradeRange(): range += rangePerLevel, level++
   UpgradeCriticalChance(): criticalChance += criticalChancePerLevel, level++
   UpgradeCriticalDamage(): criticalDamage += criticalDamagePerLevel, level++
   UpgradeArmorPiercing(): armorPiercing += armorPiercingPerLevel, level++
   ```

#### 2.8.4. Sell Tower

- Player click "Bán" trong Tower Action Menu
- **Confirm sell**:
  - Tính sell price = `tower.price * 0.5` (50% giá trị)
  - Thêm coin
  - Despawn tower (return to pool)
  - Spawn smoke effect
  - Update build node (isBuilt = false, poolType = None)
  - Show notify "Bán tháp thành công +{sellPrice} Coin"
  - Close menu và về Normal Mode

---

### 2.9. Hệ thống Main Base (Căn cứ chính)

#### 2.9.1. Main Base Properties

- **maxHealth**: Máu tối đa (định nghĩa trong MapData)
- **currentHealth**: Máu hiện tại
- **healthBar**: UI Slider hiển thị máu

#### 2.9.2. Main Base Behavior

##### Take Damage

- Khi enemy chạm vào Main Base:
  ```
  currentHealth -= enemy.damage
  currentHealth = Clamp(0, maxHealth)
  ```
- Effects:
  - Play take damage animation (DOTween)
  - Update health bar UI
  - Play sound "MainBaseHit"

##### Game Over Check

- Mỗi khi nhận damage, check:
  ```
  if currentHealth <= 0:
      GameManager.Lose()
  ```

---

### 2.10. Win/Lose Conditions

#### 2.10.1. Lose Condition

Kích hoạt khi:

- Main Base health = 0

Hệ quả:

- Hiển thị Result Menu (isWin = false)
- Play sound "Lose"
- Disable tất cả tower interactions (SetNone mode)
- Player có thể:
  - Replay level
  - Về Main Menu

#### 2.10.2. Win Condition

Kích hoạt khi:

- Hoàn thành tất cả phases
- Tất cả enemy đã bị tiêu diệt
- Main Base health > 0

Hệ quả:

- Hiển thị Result Menu (isWin = true, hasNextLevel = true/false)
- Play sound "Win"
- Disable tất cả tower interactions
- Player có thể:
  - Next Level (nếu có)
  - Replay level
  - Về Main Menu

---

## 3. GAME SYSTEMS (Hệ thống Game)

### 3.1. Object Pooling System

- Quản lý spawn/despawn tất cả objects để tối ưu performance
- **Pooled Objects**:
  - Towers (6 types)
  - Enemies (5 types)
  - Bullets
  - Effects (Bombardment, BurningShot, FrostSlow, FirstStrike, VenomStack)
  - UI elements (Popups, NotifyUI, TowerItem)
  - Ghost objects
  - Smoke effects

### 3.2. Event System

Game sử dụng Event Manager để giao tiếp giữa các hệ thống.

#### Game Events:

- **OnLoadingComplete**: Hoàn tất loading
- **OnCloseBuildMenu**: Đóng build menu
- **OnBuyTower**: Mua tower
- **OnSellTower**: Bán tower
- **OnBuildTower**: Xây tower thành công
- **OnDestroyTower**: Phá huỷ tower
- **OnCloseTowerActionMenu**: Đóng tower action menu
- **OnOpenDetailMenu**: Mở detail menu
- **OnCloseDetailMenu**: Đóng detail menu
- **OnOpenUpgradeMenu**: Mở upgrade menu
- **OnCloseUpgradeMenu**: Đóng upgrade menu
- **OnUpgradeDamage**: Nâng cấp damage
- **OnUpgradeFireRate**: Nâng cấp fire rate
- **OnUpgradeRange**: Nâng cấp range
- **OnUpgradeCriticalChance**: Nâng cấp critical chance
- **OnUpgradeCriticalDamage**: Nâng cấp critical damage
- **OnUpgradeArmorPiercing**: Nâng cấp armor piercing
- **OnUpdateDamageLevel**: Update damage level UI
- **OnUpdateFireRateLevel**: Update fire rate level UI
- **OnUpdateRangeLevel**: Update range level UI
- **OnUpdateCriticalChanceLevel**: Update critical chance level UI
- **OnUpdateCriticalDamageLevel**: Update critical damage level UI
- **OnUpdateArmorPiercingLevel**: Update armor piercing level UI
- **OnUpdateCoin**: Update coin UI
- **OnUpdatePhase**: Update phase UI (phase number, timer)

### 3.3. Data Management System

#### DataManager

- Load tất cả ScriptableObject data khi game start
- **Managed Data**:
  - **MapDataList**: Danh sách tất cả maps
  - **PoolDataList**: Danh sách pool configs cho Object Pooling

#### CurrentMapData

- Lưu thông tin map hiện tại
- **Properties**:
  - **mapData**: MapData của level đang chơi
  - **hasLoading**: Flag để biết có đang load scene không

### 3.4. Audio System

#### Music

- Background music cho mỗi scene
- Music types:
  - **MusicBG_1**: Nhạc nền chính khi gameplay

#### Sound Effects (SFX)

- **ButtonClick**: Click button
- **Coin**: Nhận coin
- **Lose**: Thua cuộc
- **Win**: Thắng cuộc
- **Fire**: Tower bắn
- **Upgrade**: Nâng cấp
- **Warning**: Cảnh báo (không đủ tiền, chọn sai vị trí)
- **NotifyChangePhase**: Thông báo chuyển phase
- **BuildTower**: Xây tower
- **Explosion**: Nổ (First Strike skill)
- **MainBaseHit**: Main Base bị đánh
- **Bombardment**: Bombardment skill kích hoạt

### 3.5. UI System

#### Menu Types

1. **MainMenu**: Menu chính
2. **HUDMenu**: Hiển thị trong gameplay (coin, phase, timer)
3. **PauseMenu**: Menu tạm dừng
4. **SettingMenu**: Cài đặt
5. **UpgradeMenu**: Nâng cấp tower
6. **BuildMenu**: Menu xây tower
7. **TowerActionMenu**: Menu action khi click tower
8. **DetailMenu**: Chi tiết tower stats và skill
9. **LoadingMenu**: Màn hình loading
10. **ChangePhaseMenu**: Thông báo chuyển phase
11. **ResultMenu**: Màn hình kết quả (Win/Lose)
12. **LevelSelectionMenu**: Chọn level

#### Popup Systems

- **Damage Popup**: Hiển thị số damage bay lên từ enemy
- **Coin Popup**: Hiển thị coin nhận được bay lên
- **Notify UI**: Thông báo ngắn phía trên màn hình

### 3.6. Camera System

- **Camera Shake**: Rung camera khi có explosion/bombardment

---

## 4. MAP STRUCTURE (Cấu trúc Map)

### 4.1. MapData Structure

Mỗi map (level) có:

- **id**: ID định danh
- **mapName**: Tên scene của map
- **CoinStart**: Coin khởi đầu
- **mainBaseHealth**: Máu Main Base
- **towerDatas**: Danh sách towers có thể xây trong map này
- **timeBetweenPhases**: Thời gian nghỉ giữa các phase (giây)
- **phases**: Danh sách các phases (xem 2.6)

### 4.2. Map Components

#### Gate Spawns

- Tag: "GateSpawns"
- Chứa nhiều gate objects
- Mỗi gate có child "SpawnPoint" (Transform)
- Enemy spawn ngẫu nhiên từ 1 trong các spawn points

#### Build Nodes

- Path: "Map/BuildNodes"
- Chứa các node objects (vị trí có thể xây tower)
- Mỗi node có:
  - Collider với layer "BuildNode"
  - Transform position để spawn tower

#### Main Base

- GameObject có:
  - Script MainBase kế thừa ITakeDamage
  - Collider trigger với tag "MainBase"
  - Health bar UI (Canvas + Slider)
  - Model với DOTween animation

#### NavMesh

- NavMesh Surface cho enemy pathfinding
- Enemy tự động tìm đường từ spawn → Main Base

---

## 5. PROGRESSION & DIFFICULTY (Tiến trình & Độ khó)

### 5.1. Level Progression

- Game có nhiều levels (maps)
- Mỗi level có difficulty và layout khác nhau
- Unlock linear: Phải thắng level 1 để mở level 2, v.v.

### 5.2. Difficulty Scaling

#### Per Phase trong cùng 1 Level

- Enemy stats tăng theo phase:
  - Health: +0-500% per phase
  - Move Speed: +0-500% per phase
  - Damage: +0-500% per phase
  - Armor: +0-500% per phase

#### Per Level

- Mỗi level có:
  - Số phase khác nhau (level sau nhiều phase hơn)
  - Enemy types khác nhau (enemy mạnh hơn ở level sau)
  - Spawn rate nhanh hơn (spawnInterval thấp hơn)
  - Coin start có thể thấp hơn
  - Main Base health có thể cao/thấp tuỳ thiết kế

### 5.3. Balancing Considerations

#### Tower Balance

- Mỗi tower có trade-off:
  - **First Strike**: Damage burst cao, nhưng chỉ effective với enemy mới
  - **Flame**: DoT damage, good cho high HP enemies
  - **Frost**: CC, giảm pressure nhưng không giết trực tiếp
  - **Poison**: Single-target focused damage, tốt cho boss
  - **Siege**: AoE damage, tốt cho group enemies
  - **Gold Hunting**: Economy focus, đánh yếu hơn nhưng kiếm coin nhanh

#### Upgrade Priority

- Player phải lựa chọn nâng cấp stat nào trước
- **Early game**: Range, Fire Rate (nhiều targets)
- **Mid game**: Damage, Armor Piercing (enemy có armor cao)
- **Late game**: Critical stats (scaling damage)

#### Economy Balance

- Starting coin → Có thể xây bao nhiêu tower ban đầu
- Coin reward → Tốc độ kiếm coin
- Tower price vs Upgrade price → Quyết định mua thêm hay nâng cấp

---

## 6. TECHNICAL SPECIFICATIONS (Đặc tả kỹ thuật)

### 6.1. Architecture Patterns

- **Singleton Pattern**: GameManager, UIManager, ShopManager, AudioManager, EventManager, ObjectPoolManager, DataManager, TowerBuildingSystem, EnemySpawner
- **Object Pooling Pattern**: Tất cả spawnable objects
- **State Machine Pattern**: EnemyBase (Move, Attack, Die states)
- **Observer Pattern**: Event System
- **ScriptableObject Pattern**: Data containers (TowerData, EnemyData, MapData, TowerSkill)

### 6.2. Key Technologies

- **Unity Engine**: Game engine
- **UniTask**: Async/await operations
- **DOTween**: Animations và tweening
- **NavMesh**: Enemy pathfinding
- **Odin Inspector**: Editor tools (Sirenix.OdinInspector)

### 6.3. Performance Optimizations

- **Object Pooling**: Tránh instantiate/destroy liên tục
- **NavMesh Baking**: Pre-calculated pathfinding
- **Overflow Detection**: Physics.OverlapSphere có giới hạn range
- **Async Loading**: Scene loading không block main thread
- **Tween Capacity**: `DOTween.SetTweensCapacity(5000, 500)`

---

## 7. UI/UX SPECIFICATIONS (Đặc tả UI/UX)

### 7.1. HUD Elements

- **Coin Display**: Số coin hiện tại (top-left hoặc top-center)
- **Phase Display**: Phase hiện tại / Total phases
- **Phase Timer**: Countdown hoặc countup timer
- **Main Base Health Bar**: Worldspace canvas trên Main Base

### 7.2. Interaction Feedback

- **Build Mode**:
  - Ghost tower preview khi select vị trí
  - Highlight build nodes khi có thể xây
- **Tower Select**:
  - Visual indicator khi click tower
- **Upgrade**:
  - Tween animation khi upgrade thành công
  - Sound feedback
- **Damage Numbers**:
  - Popup numbers với màu sắc khác nhau
  - Tween animation bay lên và fade out
- **Notifications**:
  - Toast-style notify ở góc màn hình
  - Auto-hide sau vài giây

### 7.3. Menu Flow

```
MainMenu
├─ Start Game → LevelSelectionMenu → LoadingMenu → Gameplay (HUDMenu)
│                                                      │
│                                                      ├─ Pause → PauseMenu
│                                                      ├─ Build → BuildMenu → PrepareBuild → Confirm
│                                                      ├─ Click Tower → TowerActionMenu
│                                                      │                 ├─ Upgrade → UpgradeMenu
│                                                      │                 ├─ Detail → DetailMenu
│                                                      │                 └─ Sell → Confirm
│                                                      └─ Win/Lose → ResultMenu
│                                                                        ├─ Next Level
│                                                                        ├─ Replay
│                                                                        └─ Main Menu
└─ Settings → SettingMenu
```

---

## 8. TESTABILITY REQUIREMENTS (Yêu cầu kiểm thử)

### 8.1. Unit Test Cases

#### Tower System

- **TC_TOWER_001**: Verify tower spawn from pool correctly
- **TC_TOWER_002**: Verify tower init với correct TowerData
- **TC_TOWER_003**: Verify tower detect enemy trong range
- **TC_TOWER_004**: Verify tower không detect enemy ngoài range
- **TC_TOWER_005**: Verify tower fire với đúng fire rate
- **TC_TOWER_006**: Verify tower rotate về phía target
- **TC_TOWER_007**: Verify tower stop fire khi enemy chết
- **TC_TOWER_008**: Verify tower switch target khi current target chết
- **TC_TOWER_009**: Verify tower warmup time trước khi hoạt động
- **TC_TOWER_010**: Verify tower stats upgrade correctly (mỗi stat)

#### Enemy System

- **TC_ENEMY_001**: Verify enemy spawn tại spawn point
- **TC_ENEMY_002**: Verify enemy init với correct EnemyData
- **TC_ENEMY_003**: Verify enemy di chuyển về Main Base
- **TC_ENEMY_004**: Verify enemy take damage correctly
- **TC_ENEMY_005**: Verify enemy die khi health = 0
- **TC_ENEMY_006**: Verify enemy coin reward được add khi chết
- **TC_ENEMY_007**: Verify enemy attack Main Base khi chạm vào
- **TC_ENEMY_008**: Verify enemy stats modified theo phase

#### Damage Calculation

- **TC_DAMAGE_001**: Verify base damage calculation
- **TC_DAMAGE_002**: Verify armor reduction formula
- **TC_DAMAGE_003**: Verify armor piercing calculation
- **TC_DAMAGE_004**: Verify critical hit chance
- **TC_DAMAGE_005**: Verify critical damage multiplier
- **TC_DAMAGE_006**: Verify minimum damage = 1

#### Skills

- **TC_SKILL_001**: Verify FirstStrike damage bonus trên enemy mới
- **TC_SKILL_002**: Verify FirstStrike không bonus trên cùng enemy
- **TC_SKILL_003**: Verify BurningShot apply DoT
- **TC_SKILL_004**: Verify BurningShot damage calculation
- **TC_SKILL_005**: Verify FrostSlow giảm move speed
- **TC_SKILL_006**: Verify FrostSlow duration và recovery
- **TC_SKILL_007**: Verify VenomStack tăng damage theo stack
- **TC_SKILL_008**: Verify VenomStack reset khi đổi target
- **TC_SKILL_009**: Verify VenomStack max stack limit
- **TC_SKILL_010**: Verify Bombardment trigger sau X shots
- **TC_SKILL_011**: Verify Bombardment AoE damage
- **TC_SKILL_012**: Verify BountyHunter double coin reward

#### Phase System

- **TC_PHASE_001**: Verify phase start correctly
- **TC_PHASE_002**: Verify enemy spawn với correct interval
- **TC_PHASE_003**: Verify phase duration countdown
- **TC_PHASE_004**: Verify phase change khi hoàn thành
- **TC_PHASE_005**: Verify enemy weight system spawn correctly
- **TC_PHASE_006**: Verify timeBetweenPhases delay

#### Building System

- **TC_BUILD_001**: Verify select tower với đủ coin
- **TC_BUILD_002**: Verify không thể select tower khi thiếu coin
- **TC_BUILD_003**: Verify spawn ghost tower khi prepare build
- **TC_BUILD_004**: Verify build tower tại correct node
- **TC_BUILD_005**: Verify không thể build trên node đã có tower
- **TC_BUILD_006**: Verify coin bị trừ khi build
- **TC_BUILD_007**: Verify sell tower nhận 50% coin
- **TC_BUILD_008**: Verify build node state update correctly

#### Win/Lose

- **TC_WINLOSE_001**: Verify lose khi Main Base health = 0
- **TC_WINLOSE_002**: Verify win khi complete all phases với health > 0
- **TC_WINLOSE_003**: Verify không win nếu Main Base bị phá trước khi phase end

### 8.2. Integration Test Cases

#### Gameplay Flow

- **TC_FLOW_001**: Complete 1 phase successfully
- **TC_FLOW_002**: Complete full level (all phases)
- **TC_FLOW_003**: Build tower → upgrade → kill enemies → win
- **TC_FLOW_004**: Verify phase transition flow
- **TC_FLOW_005**: Verify level progression (Level 1 → Level 2)

#### Economy Flow

- **TC_ECONOMY_001**: Start game → build towers → verify coin deduction
- **TC_ECONOMY_002**: Kill enemies → verify coin gain
- **TC_ECONOMY_003**: Upgrade tower → verify coin deduction
- **TC_ECONOMY_004**: Sell tower → verify coin gain
- **TC_ECONOMY_005**: BountyHunter tower → verify double coin

#### Combat Flow

- **TC_COMBAT_001**: Tower fire → bullet hit → enemy take damage
- **TC_COMBAT_002**: Enemy die → coin added → despawn
- **TC_COMBAT_003**: Multiple towers focus 1 enemy
- **TC_COMBAT_004**: Skill effects apply correctly during combat

### 8.3. Regression Test Cases

- Sau mỗi update code, chạy lại tất cả test cases trên
- Priority: Critical tests (damage, spawn, win/lose) trước

### 8.4. Performance Test Cases

- **TC_PERF_001**: Spawn 50 enemies simultaneously → measure FPS
- **TC_PERF_002**: 10 towers fire continuously → measure FPS
- **TC_PERF_003**: Multiple skill effects active → measure FPS
- **TC_PERF_004**: Check object pool size không leak memory

---

## 9. EDGE CASES (Trường hợp đặc biệt)

### 9.1. Gameplay Edge Cases

1. **Enemy chết trước khi bullet chạm vào**:
   - Bullet tự động despawn
   - Không gây damage hoặc trigger skill

2. **Main Base chết đúng lúc phase cuối hoàn thành**:
   - Check Main Base health trước khi declare win
   - Nếu health = 0 → Lose, không phải Win

3. **Tower bán trong khi đang fire**:
   - Stop tất cả coroutines
   - Despawn tower correctly
   - Clear references

4. **Enemy ra khỏi range trong khi tower đang fire**:
   - Tower stop fire
   - Remove target khỏi list
   - Tìm target mới

5. **Multiple skill effects cùng apply lên 1 enemy**:
   - Burning + Frost + Venom cùng lúc
   - Tất cả effects độc lập, không conflict

6. **Phase change trong khi còn enemy sống**:
   - Chờ tất cả enemy die trước khi change phase
   - Không spawn enemy mới trong lúc chờ

7. **Upgrade tower đang trong combat**:
   - Stats update ngay lập tức
   - Không interrupt fire sequence

8. **Sell tower đang được select**:
   - Despawn tower
   - Close tất cả UI menus liên quan

### 9.2. UI Edge Cases

1. **Click multiple UI buttons rapidly**:
   - Ignore input trong prepare build frame đầu tiên
   - Prevent double-click issues

2. **Open multiple menus**:
   - Close tất cả menus trước khi open menu mới
   - Hoặc stack menus properly

3. **Pause game trong phase transition**:
   - Coroutines sử dụng WaitForSeconds (affected by Time.timeScale)
   - Hoặc implement pause system riêng

---

## 10. CONSTANTS & FORMULAS SUMMARY

### 10.1. Damage Formula

```
// Step 1: Armor Reduction
effectiveArmor = enemy.armor * (1 - tower.armorPiercing)
baseDamage = tower.damage * (100 / (100 + effectiveArmor))
baseDamage = max(1, baseDamage)

// Step 2: Critical Hit
if (Random.value <= tower.criticalChance):
    finalDamage = baseDamage * tower.criticalDamage
    damageType = Critical
else:
    finalDamage = baseDamage
    damageType = Normal

// Step 3: Skill Modifier
finalDamage = skill.ModifyDamage(finalDamage)
```

### 10.2. Enemy Stats Modifier per Phase

```
modifiedHealth = baseHealth * (1 + phase.healthIncreasePercentage)
modifiedSpeed = baseSpeed * (1 + phase.moveSpeedIncreasePercentage)
modifiedDamage = baseDamage * (1 + phase.damageIncreasePercentage)
modifiedArmor = baseArmor * (1 + phase.armorIncreasePercentage)
```

### 10.3. Fire Rate Formula

```
delayBetweenShots = 1 / tower.fireRate (seconds)
```

### 10.4. Sell Price Formula

```
sellPrice = floor(tower.price * 0.5)
```

### 10.5. Default Values

- **Tower Warmup Time**: 0.5 seconds
- **Tower Prepare Fire Time**: 0.5 seconds
- **Tower Rotate Speed**: 20
- **Bullet Speed**: 10
- **Enemy Destroy Delay**: 2 seconds
- **Build Mode Ray Distance**: 100 units

---

## 11. EXPANDABILITY (Khả năng mở rộng)

### 11.1. Thêm Tower mới

1. Tạo class kế thừa `TowerBase`
2. Override `PoolType`
3. Tạo `TowerData` ScriptableObject
4. Tạo `TowerSkill` ScriptableObject (hoặc dùng skill có sẵn)
5. Add vào PoolDataList
6. Add vào MapData.towerDatas

### 11.2. Thêm Enemy mới

1. Tạo class kế thừa `EnemyBase`
2. Override `PoolType`
3. Tạo `EnemyData` ScriptableObject
4. Add vào PoolDataList
5. Add vào Phase.enemies với weight

### 11.3. Thêm Skill mới

1. Tạo class kế thừa `TowerSkill`
2. Override các methods:
   - `ModifyDamage()`: Thay đổi damage
   - `OnFire()`: Trigger khi tower bắn
   - `OnHit()`: Trigger khi bullet chạm enemy
   - `OnKill()`: Trigger khi enemy chết
3. Implement cooldown logic nếu cần
4. Tạo ScriptableObject instance
5. Assign vào TowerData

### 11.4. Thêm Map/Level mới

1. Tạo Scene mới
2. Setup NavMesh Surface
3. Tạo Main Base
4. Tạo GateSpawns với SpawnPoints
5. Tạo BuildNodes
6. Tạo `MapData` ScriptableObject với:
   - Map name = Scene name
   - Configure phases
   - Assign towers
   - Set coin start và main base health
7. Add MapData vào DataManager.MapDataList

---

## 12. KNOWN ISSUES & LIMITATIONS (Vấn đề đã biết)

### 12.1. Potential Issues

1. **Object Pool Size**:
   - Nếu spawn quá nhiều objects cùng lúc có thể hết pool
   - Cần config pool size đủ lớn trong PoolData

2. **NavMesh Baking**:
   - NavMesh phải được bake trước khi chạy game
   - Enemy không thể pathfinding nếu không có NavMesh

3. **Skill State Persistence**:
   - VenomStack, FirstStrike lưu state trong ScriptableObject
   - Có thể bị persist giữa các lần chơi nếu không destroy/reinstantiate

4. **Multiple Towers cùng Skill instance**:
   - Mỗi tower cần clone riêng skill instance để tránh conflict
   - Đã implement: `Instantiate(towerData.towerSkill)` trong TowerBase.Init()

### 12.2. Limitations

1. **Tower không thể move sau khi build**:
   - Không có mechanic di chuyển tower
   - Chỉ có thể sell và build lại

2. **Enemy path cố định**:
   - Enemy luôn đi đường ngắn nhất từ gate → main base
   - Không có logic đi vòng tránh tower

3. **Single target towers**:
   - Tower chỉ bắn 1 enemy tại 1 thời điểm
   - Không có multi-target (trừ skill AoE)

---

## APPENDIX A: Class Hierarchy

```
MonoBehaviour
├─ SingleTon<T>
│  ├─ GameManager
│  ├─ UIManager
│  ├─ ShopManager
│  ├─ AudioManager
│  ├─ EventManager
│  ├─ ObjectPoolManager
│  ├─ DataManager
│  ├─ TowerBuildingSystem
│  └─ EnemySpawner
│
├─ LoadComponents
│  ├─ TowerBase (IPoolable)
│  │  ├─ FirstStrikeTower
│  │  ├─ FlameTower
│  │  ├─ FrostTower
│  │  ├─ PoisonTower
│  │  ├─ SiegeTower
│  │  └─ GoldHuntingTower
│  │
│  ├─ Bullet (IPoolable)
│  ├─ MainBase (ITakeDamage)
│  └─ BombardmentEffect (IPoolable)
│
├─ StateMachine
│  └─ EnemyBase (ITakeDamage, IPoolable)
│     ├─ Migo
│     ├─ Wobble
│     ├─ Hellclaw
│     ├─ PurplePopper
│     └─ Tusk
│
└─ Effects
   ├─ FirstStrikeEffect (IPoolable)
   ├─ BurningShotEffect (IPoolable)
   ├─ FrostSlowEffect (IPoolable)
   └─ VenomStackEffect (IPoolable)

ScriptableObject
├─ TowerData
├─ EnemyData
├─ MapData
└─ TowerSkill
   ├─ FirstStrike
   ├─ BurningShot
   ├─ FrostSlow
   ├─ VenomStack
   ├─ Bombardment
   └─ BountyHunter
```

---

## APPENDIX B: State Machines

### Enemy State Machine

```
EnemyBase States:
├─ EnemyMoveState (di chuyển về Main Base)
├─ EnemyAttackState (tấn công Main Base) [nếu có]
└─ EnemyDieState (animation chết → despawn)
```

### Build Mode State Machine

```
TowerBuildingSystem.BuildModeState:
├─ None (không tương tác)
├─ Normal (click tower để open menu)
├─ Build (đang chọn vị trí xây)
├─ PrepareBuild (đang confirm vị trí với ghost tower)
└─ Upgrade (đang trong upgrade menu)
```

---

## DOCUMENT VERSION

- **Version**: 1.0
- **Date**: 2026-03-11
- **Author**: Generated from GAM301_Assignment codebase analysis

---

## NOTES FOR AI TEST CASE GENERATION

Khi tạo test cases từ GDD này, hãy chú ý:

1. **Priority Testing Areas**:
   - Combat mechanics (damage calculation)
   - Economy system (coin flow)
   - Phase system (spawn và progression)
   - Win/Lose conditions

2. **Boundary Values**:
   - Min/max values của các stats
   - Level limits
   - Coin = 0 cases
   - Health = 0 cases

3. **State Transitions**:
   - Phase transitions
   - Build mode transitions
   - Enemy state transitions
   - Tower upgrade/sell states

4. **Integration Points**:
   - Tower → Bullet → Enemy → Coin → UI
   - Phase → Spawn → Enemy → Main Base → Game Over
   - Build → Pay → Tower → Upgrade → Pay

5. **Performance Tests**:
   - Object pooling stress tests
   - Multiple concurrent effects
   - High enemy count scenarios

6. **Edge Cases** (Section 9):
   - Đã list chi tiết các edge cases cần test

---

**END OF DOCUMENT**
