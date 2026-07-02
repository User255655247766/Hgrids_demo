using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEngine;
using Random = UnityEngine.Random;

public class Player: MonoBehaviour
{
    public CharacterData characterInfo;
    public Equipment equipment;
    public PlayerInfo info;
    public AstarPathManager pathfinder;
    public Animator animator;
    public GridHelper nowGrid => GridGroup.Instance.SearchGrid(info.q, info.r, info.heightOrder);
    [HideInInspector]
    private List<Player> group = new List<Player>();

    public List<ItemBaseData> bagItems; 
    public List<SkillBaseData> characterSkills = new List<SkillBaseData>(); 
    public List<SummonedUnitInfo> summonedUnits = new List<SummonedUnitInfo>();
    [HideInInspector]
    public bool isMoving = false;
    [HideInInspector]
    public bool isTurn = false;
    public bool isAI = false;
    [HideInInspector]
    public bool isSkillTargeting = false;
    [HideInInspector]
    public bool isAttacking = false; 
    [HideInInspector]
    public bool beingAttacked = false; 
    [HideInInspector]
    public bool isInit = false;
    private Coroutine followToCoroutine; 
    private float moveSpeed;
    private float moveWeight;
    public float walkSpeed=>info.walkSpeed; 
    public float runSpeed=>info.runSpeed;
    public float rotateSpeed => info.rotateSpeed; 
    
    //private string attackerColor = "#F0F8FF"; 

    public Transform weaponParent; 
    private GameObject weaponModel; 

    void Start()
    {
        if (pathfinder == null)
        {
            pathfinder = this.GetComponent<AstarPathManager>();

        }
        if (animator == null)
        {
            animator = this.GetComponent<Animator>();
        }

        InitCharacterInfo();
        if (this.CompareTag("Enemy"))
            isAI = true;

        if (bagItems == null)
        {
            bagItems = new List<ItemBaseData>();
        }
        
        for (int i = 0; i < bagItems.Count; i++)
        {
            if (bagItems[i] != null)
            {
                ItemBaseData original = bagItems[i];
                ItemBaseData copy = Instantiate(original);
                bagItems[i] = copy;
            }
            else
            {
                bagItems.RemoveAt(i);
                i--;
            }
        }

        for (int i = 0; i < characterSkills.Count; i++)
        {
            SkillBaseData original = characterSkills[i];
            SkillBaseData copy = Instantiate(original);
            characterSkills[i] = copy;
        }

        StartCoroutine(AutoTeleportToInitPosition());

        isInit = true;
    }

    private IEnumerator AutoTeleportToInitPosition()
    {
        yield return new WaitUntil(() => GridGroup.Instance != null && GridGroup.Instance.isInit);

        GridHelper targetGrid = GridGroup.Instance.SearchGrid(info.q, info.r, info.heightOrder);

        if (targetGrid != null)
        {
            this.transform.position = targetGrid.info.centerPos;
        }
        
    }

    public void MoveTo(GridHelper targetGrid, LinkedList<Player> group)
    {
        if (group != null)
        {
            foreach (Player p in group)
            {
                if (p != this)
                {
                    this.group.Add(p);
                }
            }
        }

        if (pathfinder != null)
        {
            moveWeight = Mathf.Clamp(-.5f + GetDistance(nowGrid, targetGrid) / 4.0f, 0, 1);
            moveSpeed = Mathf.Lerp(walkSpeed, runSpeed, moveWeight);

            int followCount = group.Count + summonedUnits.Count;
            if (this.group != null)
            {
                foreach (Player p in this.group)
                {
                    followCount += p.summonedUnits.Count;
                }
            }

            CoroutineManager.Instance.StopGroup(info.name);
            animator.SetBool("isMoving", true);
            //animator.SetBool("isMoving", false);
            CoroutineManager.Instance.AddTask(pathfinder.FindPath(nowGrid, targetGrid), info.name);
            CoroutineManager.Instance.AddTask(pathfinder.GetNearGrids(followCount, StartFollow), info.name);
            CoroutineManager.Instance.AddTask(pathfinder.CharacterMove(moveSpeed, info.rotateSpeed, moveWeight), info.name);
            CoroutineManager.Instance.StartGroup(info.name);

        }
    }


    public void StartFollow(List<GridHelper> near)
    {
        if (group.Count + summonedUnits.Count == 0)
        {
            return;
        }
        if (followToCoroutine != null)
        {
            StopCoroutine(followToCoroutine);
            followToCoroutine = null;
        }
        followToCoroutine = StartCoroutine(Follow(near));
    }

    public IEnumerator Follow(List<GridHelper> nearGrids)
    {
        
        List<GridHelper> gridSnapshot = new List<GridHelper>(nearGrids);
        
        List<Player> followerGroup = new List<Player>();
        foreach (Player c in group)
        {
            followerGroup.Add(c);
        }


        foreach (SummonedUnitInfo unitInfo in summonedUnits)
        {
            followerGroup.Add(unitInfo.character);
        }
        foreach (Player c in group)
        {
            foreach (SummonedUnitInfo unitInfo in c.summonedUnits)
            {
                followerGroup.Add(unitInfo.character);
            }
        }
        
        for (int i = 0; i < gridSnapshot.Count; i++)
        {
            
            if(i >= followerGroup.Count)
            {
                break;
            }
            Player follower = null;
            if (followerGroup.Count > i)
            {
                follower = followerGroup[i];
            }
            if(follower != null && follower.pathfinder != null && gridSnapshot[i] != null)
            {
                yield return new WaitForSeconds(0.5f); 
                CoroutineManager.Instance.StopGroup(follower.info.name); 
                CoroutineManager.Instance.AddTask(follower.pathfinder.FindPath(follower.nowGrid, gridSnapshot[i]), follower.info.name); 
                CoroutineManager.Instance.AddTask(follower.pathfinder.CharacterMove(moveSpeed - (i + 1) * 0.05f, follower.info.rotateSpeed, moveWeight), follower.info.name); 
                CoroutineManager.Instance.StartGroup(follower.info.name); 
            }
            
        }
        this.group.Clear();
    }

    public IEnumerator Attack(Player attackTarget)
    {
        if(info.actionPoint < 2 || info.hp <= 0) 
        {
            Debug.Log($"Cant Attack, actionPoint{info.actionPoint}");
            yield break;
        }
        isAttacking = true; 
        
        Vector3 direction = (attackTarget.transform.position - this.transform.position).normalized;
        Quaternion startRotation = this.transform.rotation; 
        Quaternion endRotation = Quaternion.LookRotation(direction); 
        float rotateWeight = 0;
        while (Quaternion.Angle(this.transform.rotation, endRotation) > 0.05f)
        {
            rotateWeight += Time.deltaTime * info.rotateSpeed;
            this.transform.rotation = Quaternion.Slerp(startRotation, endRotation, rotateWeight);
            yield return null;
        }
        transform.rotation = endRotation;
        
        SetTriggerAttackAnimation();

        Debug.Log($"{info.name} Attack {attackTarget.info.name}");
        yield return new WaitWhile(() => isAttacking);

        
        DiceResult attackRoll = null;
        
        DiceResult damageRoll = null;
        int damageDiceCount = info.damageDiceCount;
        
        yield return DemageManager.Instance.RollDice(DiceType.attackDice, 1, 20, GetRollModifier(), info.bustPortrait, (result) => attackRoll = result);
        
        if (attackRoll.criticalMiss)
        {
            if (isTurn)
            {
                info.actionPoint -= 2; 
                UITurn.Instance.UpdateActionBall(info.actionPoint, 0);
            }
            yield break;
            
        }
        else if (attackRoll.criticalHit)
        {
            damageDiceCount *= 2;
        }
        
        
        yield return DemageManager.Instance.RollDice(DiceType.damageDice, damageDiceCount, info.damageDiceSides, GetRollModifier(), info.bustPortrait, (result) => damageRoll = result);

        
        attackTarget.TakeDamage(attackRoll, damageRoll); 
        
        yield return new WaitWhile(() => attackTarget.beingAttacked);
        if (isTurn)
        {
            info.actionPoint -= 2; 
            UITurn.Instance.UpdateActionBall(info.actionPoint, 0);
        }
    }
    public IEnumerator OpportunityAttack(Player attackTarget)
    {

        if (attackTarget.info.hp <= 0)
        {
            yield break;
        }

        isAttacking = true;

        Vector3 direction = (attackTarget.transform.position - this.transform.position).normalized;
        Quaternion startRotation = this.transform.rotation;
        Quaternion endRotation = Quaternion.LookRotation(direction);
        float rotateWeight = 0;
        while (Quaternion.Angle(this.transform.rotation, endRotation) > 0.05f)
        {
            rotateWeight += Time.deltaTime * info.rotateSpeed;
            this.transform.rotation = Quaternion.Slerp(startRotation, endRotation, rotateWeight);
            yield return null;
        }
        transform.rotation = endRotation;
        SetTriggerAttackAnimation();

        yield return new WaitWhile(() => isAttacking);
        DiceResult attackpoint = null;

        DiceResult damagepoint = null;
        int damageDiceCount = info.damageDiceCount;

        yield return DemageManager.Instance.RollDice(DiceType.attackDice, 1, 20, GetRollModifier(), info.bustPortrait, (result) => attackpoint = result);



        yield return DemageManager.Instance.RollDice(DiceType.damageDice, damageDiceCount, info.damageDiceSides, GetRollModifier(), info.bustPortrait, (result) => damagepoint= result);


        attackTarget.TakeDamage(attackpoint, damagepoint);

        yield return new WaitWhile(() => attackTarget.beingAttacked);


    }
    public IEnumerator CounterAttack(Player counterTarget)
    {
        if (info.actionPoint < 2 || info.hp <= 0 || counterTarget.info.hp <= 0) 
        {
            Debug.Log($"Cant CountAttack, actionPoint{info.actionPoint}");
            yield break;
        }
        isAttacking = true; 
        
        Vector3 direction = (counterTarget.transform.position - this.transform.position).normalized;
        Quaternion startRotation = this.transform.rotation; 
        Quaternion endRotation = Quaternion.LookRotation(direction); 
        float rotateWeight = 0;
        while (Quaternion.Angle(this.transform.rotation, endRotation) > 0.05f)
        {
            rotateWeight += Time.deltaTime * info.rotateSpeed;
            this.transform.rotation = Quaternion.Slerp(startRotation, endRotation, rotateWeight);
            yield return null;
        }
        transform.rotation = endRotation;
        
        SetTriggerAttackAnimation();

        Debug.Log($"{info.name} CounterAttack {counterTarget.info.name}");
        yield return new WaitWhile(() => isAttacking);

        DiceResult attackRoll = null;
        DiceResult damageRoll = null;
        int damageDiceCount = info.damageDiceCount;
        
        yield return DemageManager.Instance.RollDice(DiceType.attackDice, 1, 20, GetRollModifier(), info.bustPortrait, (result) => attackRoll = result);
        
        if (attackRoll.criticalMiss)
        {
            if (isTurn)
            {
                info.actionPoint -= 2; 
                UITurn.Instance.UpdateActionBall(info.actionPoint, 0);
            }
            yield break;
        }
        else if (attackRoll.criticalHit)
        {
            damageDiceCount *= 2;
        }
       
        
        yield return DemageManager.Instance.RollDice(DiceType.damageDice, damageDiceCount, info.damageDiceSides, GetRollModifier(), info.bustPortrait, (result) => damageRoll = result);

        
        counterTarget.TakeDamage(attackRoll, damageRoll); 

        yield return new WaitWhile(() => counterTarget.beingAttacked);
        info.actionPoint -= 2; 
    }
    public IEnumerator AppplySkillEffectsOnTarget(EffectApplicationSkillData skill, HashSet<Player> effectsTarget)
    {
        Debug.Log("AppplySkillEffectsOnTarget1");
        if (skill.damageDiceCount > 0 && !string.IsNullOrEmpty(skill.animationTriggerStr) && skill.animationTriggerStr != "")
        {
            isAttacking = true; 
        }
        SetTriggerSkillAnimation(skill); 
        yield return new WaitWhile(() => isAttacking);
        Debug.Log("AppplySkillEffectsOnTarget2");

        
        if (skill.damageDiceCount > 0)
        {
            
            DiceResult attackRoll = null;
            
            DiceResult damageRoll = null;
            int damageDiceCount = skill.damageDiceCount;
            
            yield return DemageManager.Instance.RollDice(DiceType.attackDice, 1, 20, GetRollModifier(), info.bustPortrait, (result) => attackRoll = result);
            
            if (attackRoll.criticalMiss)
            {
                yield break;
            }
            else if (attackRoll.criticalHit)
            {
                damageDiceCount *= 2;
            }
            
            yield return DemageManager.Instance.RollDice(DiceType.damageDice, damageDiceCount, skill.damageDiceSides, GetRollModifier(), info.bustPortrait, (result) => damageRoll = result);

            
            foreach (Player target in effectsTarget)
            {
                bool isHit = target.TakeDamage(attackRoll, damageRoll); 
                
               
                yield return null; 
            }
        }
        
        // else
        // {
            
            
        //     if (skill.applicateBuffs.Count > 0)
        //     {
        //         foreach (Player target in effectsTarget)
        //         {
                   
        //             yield return null; 
        //         }
        //     }
        // }

        
        // if (isTurn)
        // {
        //     foreach (Buff buff in skill.applicateBuffs)
        //     {
        //         if (buff.initiativeModifier > 0)
        //         {
        //             yield return TurnManager.Instance.ResortTurnParticipants();
        //             yield break;
        //         }
        //     }
        // }
    }
    public bool TakeDamage(DiceResult attackDice, DiceResult damageDice)
    {
        if((attackDice.totalValue < info.armorClass && !attackDice.criticalHit) || attackDice.criticalMiss)
        {
            beingAttacked = false;
            
            if (DamageTextManager.Instance != null)
            {
                DamageTextManager.Instance.ShowDodgeText(this.transform);
            }
            
            return false;
        }

        // 确保伤害不为负数
        int actualDamage = Mathf.Max(0, damageDice.totalValue);
        info.hp -= actualDamage;
        beingAttacked = true; 
        
        if (DamageTextManager.Instance != null)
        {
            DamageTextManager.Instance.ShowDamageText(this.transform, actualDamage, attackDice.criticalHit);
        }

        if (this == GroupManager.Instance.leader) 
        {
            UIHealthPoint.Instance.UpdateLeaderHpBar();
        }
        else
        {
            UIHealthPoint.Instance.ShowTargetHpPanel(this); 
        }
        if (isTurn) 
        {
            UITurn.Instance.UpdateTurnPortraitHpBarFill(this);
        }

        

        if (info.hp > 0)
        {
            animator.SetTrigger("takeDamage");
        }
        else
        {
            StartCoroutine(Die());
        }
        return true;
    }
    
   
    public IEnumerator Die()
    {
        beingAttacked = false;

        info.hp = 0;
        animator.SetBool("dieState", true);
        animator.SetTrigger("die"); 
        this.GetComponent<BoxCollider>().enabled = false; 

        
        if (CompareTag("Player"))
        {
            GroupManager.Instance.RemoveCharacter(this);
        }
        
        
        if (isTurn)
        {
            isTurn = false; 
            TurnManager.Instance.RemoveParticipant(this); 
        }

    
        
        if (summonedUnits.Count > 0)
        {
            yield return new WaitWhile(() => UITurn.Instance.relayouting);
            foreach (SummonedUnitInfo unitInfo in summonedUnits.ToList())
            {
                if (unitInfo.inheritSummonerLifespan && unitInfo.character.info.hp > 0)
                {
                    yield return unitInfo.character.Die(); 
                    summonedUnits.Remove(unitInfo);
                }
            }
        }

        
    }
    private Dictionary<string, int> GetRollModifier()
    {
        Dictionary<string, int> modifiers = new Dictionary<string, int>();

        switch (info.attackType)
        {
            case AttackType.strength:
                modifiers.Add("力量", (info.strength - 8) / 2);
                break;
            case AttackType.finesse:
                modifiers.Add("灵巧", (info.finesse - 8) / 2);
                break;
            case AttackType.intelligence:
                modifiers.Add("智力", (info.intelligence - 8) / 2);
                break;
        }

        if (info.proficiency > 0)
        {
            modifiers.Add("Proficiency", info.proficiency);
        }

        return modifiers;
    }

    public IEnumerator CreatSummonedUnitOnTargetGrids(SummonSkillData skill, HashSet<GridHelper> summonedUnitGrids)
    {
        isAttacking = true;
        
        
        SetTriggerSkillAnimation(skill);
        yield return new WaitWhile(() => isAttacking);
        

        List<Player> units = new List<Player>();

        for (int i = 0; i < summonedUnitGrids.Count; i++)
        {
            Player unit = Instantiate(skill.summonedUnitPrefab).GetComponent<Player>();

            unit.tag = this.tag;
            units.Add(unit);
            yield return null;
        }

        int index = 0;
        foreach (GridHelper grid in summonedUnitGrids)
        {
            Player unit = units[index];
            unit.info.name += $"(SummonedBy{info.name}{summonedUnits.Count})";

            unit.info.q = grid.info.q;
            unit.info.r = grid.info.r;
            unit.info.heightOrder = grid.info.heightOrder;
            unit.transform.position = grid.transform.position;

            summonedUnits.Add(new SummonedUnitInfo()
            {
                character = unit,
                inheritSummonerLifespan = skill.inheritSummonerLifespan
            });
            index++;
        }

        if (isTurn)
        {
            yield return TurnManager.Instance.AddParticipant(units);
        }
        else
        {
            if (animator != null)
            {
                animator.SetBool("combat", false);

            }
        }
    }
    
     private void SetTriggerSkillAnimation(SkillBaseData skill)
    {
        if(string.IsNullOrEmpty(skill.animationTriggerStr) || skill.animationTriggerStr == "")
        {
            return;
        }
        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            if (param.type == AnimatorControllerParameterType.Trigger && param.name == skill.animationTriggerStr)
            {
                animator.SetTrigger(skill.animationTriggerStr);
                return;
            }
            
        }
    }
    private void SetTriggerAttackAnimation()
    {

        if (equipment.weaponEquipment == null || equipment.weaponEquipment.weaponType == WeaponType.Sword)
        {
            animator.SetTrigger("swordAttack");

        }

        else if (equipment.weaponEquipment.weaponType == WeaponType.Bow)
        {
            animator.SetTrigger("bowAttack");

        }

        else if (equipment.weaponEquipment.weaponType == WeaponType.Staff)
        {
            animator.SetTrigger("staffAttack");

        }
        
    }
    
   

    public void Equip(EquipmentItemData item)
    {
        Debug.Log($"角色名称: {info.name}");
        
        if (item == null)
        {
            Debug.LogError("❌ [错误] 装备物品为 null");
            return;
        }
        
        if(item.type == EquipmentType.Helmet)
        {
            
            if (equipment.helmetEquipment != null && equipment.helmetEquipment != item)
            {
                Unequip(equipment.helmetEquipment);
            }
            
            equipment.helmetEquipment = item;
        }
        else if (item.type == EquipmentType.Chest)
        {
            if (equipment.chestEquipment != null && equipment.chestEquipment != item)
            {
                Unequip(equipment.chestEquipment);
            }
            equipment.chestEquipment = item;
        }
        else if (item.type == EquipmentType.Glowes)
        {
            if (equipment.glowesEquipment != null && equipment.glowesEquipment != item)
            {
                Unequip(equipment.glowesEquipment);
            }
            equipment.glowesEquipment = item;
        }
        else if (item.type == EquipmentType.Belt)
        {
            if (equipment.beltEquipment != null && equipment.beltEquipment != item)
            {
                Unequip(equipment.beltEquipment);
            }
            equipment.beltEquipment = item;
        }
        else if (item.type == EquipmentType.Boots)
        {
            if (equipment.bootsEquipment != null && equipment.bootsEquipment != item)
            {
                Unequip(equipment.bootsEquipment);
            }
            equipment.bootsEquipment = item;
        }
        else if (item.type == EquipmentType.Amulet)
        {
            if (equipment.amuletEquipment != null && equipment.amuletEquipment != item)
            {
                Unequip(equipment.amuletEquipment);
            }
            equipment.amuletEquipment = item;
        }
        else if (item.type == EquipmentType.Ring)
        {
            if (equipment.leftRingEquipment != null && equipment.leftRingEquipment != item)
            {
                if(equipment.rightRingEquipment != null && equipment.rightRingEquipment != item)
                {
                    Unequip(equipment.leftRingEquipment);
                    equipment.leftRingEquipment = item;
                }
                else
                {
                    equipment.rightRingEquipment = item;
                }
            }
            else
            {
                equipment.leftRingEquipment = item;
            }
        }
        else if (item.type == EquipmentType.Leggings)
        {
            if (equipment.leggingsEquipment != null && equipment.leggingsEquipment != item)
            {
                Unequip(equipment.leggingsEquipment);
            }
            equipment.leggingsEquipment = item;
        }
        else if (item.type == EquipmentType.Weapon)
        {
            if (equipment.weaponEquipment != null && equipment.weaponEquipment != item)
            {
                Unequip(equipment.weaponEquipment);
            }
            equipment.weaponEquipment = item;
        }

        
        info.maxHp += item.maxHpModifier;
        info.hp += item.maxHpModifier;
        info.attackDistance += item.attackDistanceModifier;
        info.strength += item.strengthModifier;
        info.finesse += item.finesseModifier;
        info.intelligence += item.intelligenceModifier;
        info.charisma += item.charismaModifier;
        info.wits += item.witsModifier;
        info.baseDamage += item.damageDiceCountModifier;
        info.damageVariancePercent += item.damageDiceSidesModifier / 100f;  // 修复：除以100转换回小数
        info.armorClass += item.armorClassModifier;
        info.initiative += item.initiativeModifier;
        info.walkSpeed += item.speedModifier;
        info.runSpeed += item.speedModifier;

        
        if (isTurn && item.initiativeModifier != 0)
        {
            StartCoroutine(TurnManager.Instance.ResortTurnParticipants());
        }

        
        if (item.type == EquipmentType.Weapon)
        {
            weaponModel = Instantiate(item.model, weaponParent);
            
            // 计算补偿缩放：抵消父物体的缩放影响
            Vector3 parentWorldScale = weaponParent.lossyScale;
            Vector3 compensatingScale = new Vector3(
                1f / parentWorldScale.x,
                1f / parentWorldScale.y,
                1f / parentWorldScale.z
            );
            
            if (item.weaponType == WeaponType.Sword)
            {
                weaponModel.transform.localScale = compensatingScale * 1.5f;
                weaponModel.transform.localPosition = new Vector3(5, 5, -0.0005f);
                weaponModel.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            }
            else if (item.weaponType == WeaponType.Bow)
            {
                weaponModel.transform.localScale = compensatingScale * 2.0f;
                weaponModel.transform.localPosition = new Vector3(5, 5, -0.0005f);
                weaponModel.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            }
            else if (item.weaponType == WeaponType.Staff)
            {
                weaponModel.transform.localScale = compensatingScale * 1.8f;
                weaponModel.transform.localPosition = new Vector3(5, 5, -0.0005f);
                weaponModel.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            }
        }

        
        // if (item.equipmentItemBuffs.Count > 0)
        // {
        //     foreach(Buff buff in item.equipmentItemBuffs)
        //     {
        //         BuffManager.Instance.AddBuff(this, buff);
        //     }
        // }
        
        
        if (item.equipmentItemSkills.Count > 0)
        {
            foreach (SkillBaseData skill in item.equipmentItemSkills)
            {
                SkillManager.Instance.LearnSkill(this, skill);
            }
        }

        
        if (GroupManager.Instance != null && this == GroupManager.Instance.leader)
        {
            UIPartyCharacterManager.Instance.UpdateCharacterPanel(this);
            UIHealthPoint.Instance.UpdateLeaderHpBar(); 
        }
    }

    
    
    
    
    
    public void Unequip(EquipmentItemData item)
    {
        
        if (item.type == EquipmentType.Helmet && item == equipment.helmetEquipment)
        {
            equipment.helmetEquipment = null;
        }
        else if (item.type == EquipmentType.Chest && item == equipment.chestEquipment)
        {
            equipment.chestEquipment = null;
        }
        else if (item.type == EquipmentType.Glowes && item == equipment.glowesEquipment)
        {
            equipment.glowesEquipment = null;
        }
        else if (item.type == EquipmentType.Belt && item == equipment.beltEquipment)
        {
            equipment.beltEquipment = null;
        }
        else if (item.type == EquipmentType.Boots && item == equipment.bootsEquipment)
        {
            equipment.bootsEquipment = null;
        }
        else if (item.type == EquipmentType.Amulet && item == equipment.amuletEquipment)
        {
            equipment.amuletEquipment = null;
        }
        else if (item.type == EquipmentType.Ring)
        {
            if (equipment.leftRingEquipment == item)
            {
                equipment.leftRingEquipment = null;
            }
            else if (equipment.rightRingEquipment == item)
            {
                equipment.rightRingEquipment = null;
            }
        }
        else if (item.type == EquipmentType.Leggings && item == equipment.leggingsEquipment)
        {
            equipment.leggingsEquipment = null;
        }
        else if (item.type == EquipmentType.Weapon && item == equipment.weaponEquipment)
        {
            equipment.weaponEquipment = null;
        }

        
        info.maxHp -= item.maxHpModifier;
        info.hp -= item.maxHpModifier;
        info.attackDistance -= item.attackDistanceModifier;
        info.strength -= item.strengthModifier;
        info.finesse -= item.finesseModifier;
        info.intelligence -= item.intelligenceModifier;
        info.charisma -= item.charismaModifier;
        info.wits -= item.witsModifier;
        info.baseDamage -= item.damageDiceCountModifier;
        info.damageVariancePercent -= item.damageDiceSidesModifier / 100f;  // 修复：除以100转换回小数
        info.armorClass -= item.armorClassModifier;
        info.initiative -= item.initiativeModifier;
        info.walkSpeed -= item.speedModifier;
        info.runSpeed -= item.speedModifier;

        
        if (isTurn && item.initiativeModifier != 0)
        {
            StartCoroutine(TurnManager.Instance.ResortTurnParticipants());
        }

        
        // if (item.equipmentItemBuffs.Count > 0)
        // {
        //     foreach (Buff buff in item.equipmentItemBuffs)
        //     {
        //         BuffManager.Instance.RemoveBuff(this, buff);
        //     }
        // }

        
        if (item.equipmentItemSkills.Count > 0)
        {
            foreach (SkillBaseData skill in item.equipmentItemSkills)
            {
                SkillManager.Instance.RemoveSkill(this, skill);
            }
        }

        
        if (this == GroupManager.Instance.leader)
        {
            UIPartyCharacterManager.Instance.UpdateCharacterPanel(this);
            UIHealthPoint.Instance.UpdateLeaderHpBar(); 
        }

        
        if (item.type == EquipmentType.Weapon)
        {
            if (weaponModel != null)
            {
                Destroy(weaponModel);
            }
        }

        
        bagItems.Add(item);
        UIPartyInventoryManager.Instance.AddItemToBag(this, item);
    }

    
    
    
    
    
    public void DropEquipment(EquipmentItemData item)
    {
        
        if (item.type == EquipmentType.Helmet && item == equipment.helmetEquipment)
        {
            equipment.helmetEquipment = null;
        }
        else if (item.type == EquipmentType.Chest && item == equipment.chestEquipment)
        {
            equipment.chestEquipment = null;
        }
        else if (item.type == EquipmentType.Glowes && item == equipment.glowesEquipment)
        {
            equipment.glowesEquipment = null;
        }
        else if (item.type == EquipmentType.Belt && item == equipment.beltEquipment)
        {
            equipment.beltEquipment = null;
        }
        else if (item.type == EquipmentType.Boots && item == equipment.bootsEquipment)
        {
            equipment.bootsEquipment = null;
        }
        else if (item.type == EquipmentType.Amulet && item == equipment.amuletEquipment)
        {
            equipment.amuletEquipment = null;
        }
        else if (item.type == EquipmentType.Ring)
        {
            if (equipment.leftRingEquipment == item)
            {
                equipment.leftRingEquipment = null;
            }
            else if (equipment.rightRingEquipment == item)
            {
                equipment.rightRingEquipment = null;
            }
        }
        else if (item.type == EquipmentType.Leggings && item == equipment.leggingsEquipment)
        {
            equipment.leggingsEquipment = null;
        }
        else if (item.type == EquipmentType.Weapon && item == equipment.weaponEquipment)
        {
            equipment.weaponEquipment = null;
        }

        
        info.maxHp -= item.maxHpModifier;
        info.hp -= item.maxHpModifier;
        info.attackDistance -= item.attackDistanceModifier;
        info.strength -= item.strengthModifier;
        info.finesse -= item.finesseModifier;
        info.intelligence -= item.intelligenceModifier;
        info.charisma -= item.charismaModifier;
        info.wits -= item.witsModifier;
        info.baseDamage -= item.damageDiceCountModifier;
        info.damageVariancePercent -= item.damageDiceSidesModifier;
        info.armorClass -= item.armorClassModifier;
        info.initiative -= item.initiativeModifier;
        info.walkSpeed -= item.speedModifier;
        info.runSpeed -= item.speedModifier;

        
        if (isTurn && item.initiativeModifier != 0)
        {
            StartCoroutine(TurnManager.Instance.ResortTurnParticipants());
        }

        
        // if (item.equipmentItemBuffs.Count > 0)
        // {
        //     foreach (Buff buff in item.equipmentItemBuffs)
        //     {
        //         BuffManager.Instance.RemoveBuff(this, buff);
        //     }
        // }

        
        if (item.equipmentItemSkills.Count > 0)
        {
            foreach (SkillBaseData skill in item.equipmentItemSkills)
            {
                SkillManager.Instance.RemoveSkill(this, skill);
            }
        }

        
        if (item.type == EquipmentType.Weapon)
        {
            if (weaponModel != null)
            {
                Destroy(weaponModel);
            }
        }

        
        if (this == GroupManager.Instance.leader)
        {
            UIPartyCharacterManager.Instance.UpdateCharacterPanel(this);
            UIHealthPoint.Instance.UpdateLeaderHpBar(); 
        }
    }

        public void OnAttackAnimationEnd()
    {
        Debug.Log("OnAttackAnimationEnd");
        isAttacking = false; 
    }
    public void OnBeAttackedAnimationEnd()
    {
        beingAttacked = false;
    }


    // public void Consume(ConsumableItemData item)
    // {
    //     if (this.isTurn)
    //     {
    //         info.actionPoint--;
    //     }
    //     //BuffManager.Instance.AddBuff(this, item.comsumableItemBuff);
    // }
    
    public void Consume(ConsumableItemData item)
    {
        if (item == null)
        {
            Debug.LogWarning("消耗品为空");
            return;
        }

        Debug.Log($"使用消耗品: {item.itemName}");

        switch (item.consumableType)
        {
            case ConsumableType.HealthPotion:
                UseHealthPotion(item);
                break;
            
            default:
                Debug.LogWarning($"未处理的消耗品类型: {item.consumableType}");
                break;
        }

        if (this.isTurn)
        {
            info.actionPoint--;
        }

        Debug.Log($"消耗行动点，剩余: {info.actionPoint}");
    }

    private void UseHealthPotion(ConsumableItemData item)
    {
        int healAmount = item.healAmount;
        int beforeHp = info.hp;
        
        info.hp = Mathf.Min(info.hp + healAmount, info.maxHp);
        int actualHeal = info.hp - beforeHp;
        
        Debug.Log($"治疗: 恢复 {actualHeal} 点生命值 (HP: {beforeHp} -> {info.hp})");

        DamageTextManager.Instance.ShowHealText(this.transform, actualHeal);

        UIHealthPoint.Instance.UpdateLeaderHpBar();
    }

     private void OnMouseEnter()
    {
        if(this != GroupManager.Instance.leader)
        {
            UIHealthPoint.Instance.ShowTargetHpPanel(this);
        }
    }

    
    
    
    private void OnMouseExit()
    {
        UIHealthPoint.Instance.HideTargetHpPanel();
    }
    
    
    
    public void SortBagItems(string sortType)
    {
        if(sortType == "type")
        {
            bagItems.Sort(new ItemTypeComparer());
        }
        else if(sortType == "value")
        {
            bagItems.Sort(new ItemValueComparer());
        }
        else if(sortType == "weight")
        {
            bagItems.Sort(new ItemWeightComparer());
        }
    }



    private float GetDistance(GridHelper start,GridHelper end )
    {if (start == null || end == null)
    {
        Debug.LogError("GridHelper 参数为空！");
        Debug.Log($"start: {start}, end: {end}");
        return int.MaxValue; // 或者返回一个很大的值表示无效
    }
        int dq = Mathf.Abs(end.info.q - start.info.q);
        int dr = Mathf.Abs(end.info.r - start.info.r);
        int ds = Mathf.Abs(end.info.s - start.info.s);
        return (dq + dr + ds) / 2.0f;
        /*相邻距离
        起点: (0, 0, 0)
        终点: (1, 0, -1)  // 东边邻居

        dq = |1 - 0| = 1
        dr = |0 - 0| = 0
        ds = |-1 - 0| = 1
        거리 = (1 + 0 + 1) / 2 = 1

        无论q还是r还是s，有两个为1则都是1
        */

    
    }
      private void InitCharacterInfo()
    {
        
        info.name = characterInfo.characterName;
        info.level = characterInfo.level;
        info.maxHp = characterInfo.maxHp;
        info.hp = characterInfo.hp;
        info.attackDistance = characterInfo.attackDistance;
        info.strength = characterInfo.strength;
        info.finesse = characterInfo.finesse;
        info.intelligence = characterInfo.intelligence;
        info.charisma = characterInfo.charisma;
        info.wits = characterInfo.wits;
        info.armorClass = characterInfo.armorClass;
        info.attackType = characterInfo.attackType;
        info.proficiency = characterInfo.proficiency;
        info.initiative = characterInfo.initiative;
        info.actionPoint = characterInfo.actionPoint;
        info.walkSpeed = characterInfo.walkSpeed;
        info.runSpeed = characterInfo.runSpeed;
        info.rotateSpeed = characterInfo.rotateSpeed;
        info.q = characterInfo.q;
        info.r = characterInfo.r;
        info.heightOrder = characterInfo.heightOrder;
        info.portrait = characterInfo.portrait;
        info.bustPortrait = characterInfo.bustPortrait;

        
        if (equipment.helmetEquipment != null)
        {
            equipment.helmetEquipment = Instantiate(equipment.helmetEquipment); 
            Equip(equipment.helmetEquipment);
        }
        if (equipment.chestEquipment != null)
        {
            equipment.chestEquipment = Instantiate(equipment.chestEquipment);
            Equip(equipment.chestEquipment);
        }
        if (equipment.glowesEquipment != null)
        {
            equipment.glowesEquipment = Instantiate(equipment.glowesEquipment);
            Equip(equipment.glowesEquipment);
        }
        if (equipment.beltEquipment != null)
        {   equipment.beltEquipment = Instantiate(equipment.beltEquipment);
            Equip(equipment.beltEquipment);
        }
        if (equipment.bootsEquipment != null)
        {   equipment.bootsEquipment = Instantiate(equipment.bootsEquipment);
            Equip(equipment.bootsEquipment);
        }
        if (equipment.amuletEquipment != null)
        {   equipment.amuletEquipment = Instantiate(equipment.amuletEquipment);
            Equip(equipment.amuletEquipment);
        }
        if (equipment.leftRingEquipment != null)
        {   equipment.leftRingEquipment = Instantiate(equipment.leftRingEquipment);
            Equip(equipment.leftRingEquipment);
        }
        if (equipment.rightRingEquipment != null)
        {   equipment.rightRingEquipment = Instantiate(equipment.rightRingEquipment);
            Equip(equipment.rightRingEquipment);
        }
        if (equipment.leggingsEquipment != null)
        {   equipment.leggingsEquipment = Instantiate(equipment.leggingsEquipment);
            Equip(equipment.leggingsEquipment);
        }
        if (equipment.weaponEquipment != null)
        {   equipment.weaponEquipment = Instantiate(equipment.weaponEquipment);
            Equip(equipment.weaponEquipment);
        }
    }
}

[System.Serializable]
public class Equipment
{
    public EquipmentItemData helmetEquipment;
    public EquipmentItemData chestEquipment;
    public EquipmentItemData glowesEquipment;
    public EquipmentItemData beltEquipment;
    public EquipmentItemData bootsEquipment;
    public EquipmentItemData amuletEquipment;
    public EquipmentItemData leftRingEquipment;
    public EquipmentItemData rightRingEquipment;
    public EquipmentItemData leggingsEquipment;
    public EquipmentItemData weaponEquipment;
}

[System.Serializable]
public class PlayerInfo
{
    public string name;
    public int level;
    public int hp = 5;
    public int maxHp = 5;

    public int attackDistance = 1; 

    public int strength = 8; //力量
    public int finesse = 8; 
    public int intelligence = 8; //智力
    public int constitution = 8; 
    public int charisma = 8;
    public int wits = 8; 

    public int damageDiceCount => baseDamage;            // 表示基础伤害
    public int damageDiceSides => Mathf.RoundToInt(damageVariancePercent * 100);


    public int baseDamage = 10;          


    public float damageVariancePercent = 0.2f; 

    public int armorClass; 

    public AttackType attackType; 
    public int proficiency; 

    public int initiative; 
    public float actionPoint; 

    public float walkSpeed; 
    public float runSpeed; 
    public float rotateSpeed; 

    

    
    public int q;
    public int r;
    public int s => -q - r;
    public int heightOrder;

    public Sprite portrait; 
    public Sprite bustPortrait; 
}
public class SummonedUnitInfo
{
    public Player character;
    public bool inheritSummonerLifespan = false;
}

public class CharacterInitComparer : IComparer<Player>
{
    public int Compare(Player a, Player b) => b.info.initiative.CompareTo(a.info.initiative);

}