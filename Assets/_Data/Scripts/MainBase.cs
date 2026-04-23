using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class MainBase : LoadComponents, ITakeDamage
{
    [SerializeField] int maxHealth;
    [SerializeField] int currentHealth;
    public int CurrentHealth => currentHealth;
    [SerializeField] DOTweenAnimation takeDamageAnimation;
    [SerializeField] Slider healthBar;

    public void Init(int health)
    {
        maxHealth = health;
        this.currentHealth = maxHealth;
        healthBar.maxValue = this.maxHealth;
        healthBar.value = this.currentHealth;
    }

    //Trừ máu (Chính), cập nhật UI, kiểm tra thua cuộc, chạy animation,
    public bool TakeDamage(object arg = null)
    {
        int damage = (int)arg;

        int health = currentHealth - damage;
        currentHealth = Mathf.Clamp(health, 0, maxHealth);

        OnTakeDamage();

        if (currentHealth <= 0)
        {
            //Gọi event game over
            GameManager.Instance.Lose();
            return true;
        }
        return false;
    }

    protected override void LoadComponent()
    {
        if (takeDamageAnimation == null)
            takeDamageAnimation = transform.Find("Model").GetComponent<DOTweenAnimation>();

        if (healthBar == null)
            healthBar = transform.Find("HealthCanvas/HealthBar").GetComponent<Slider>();
    }

    protected override void LoadComponentRuntime()
    {

    }

    private void OnTakeDamage()
    {
        healthBar.value = currentHealth;
        takeDamageAnimation.DORestart();
        AudioManager.Instance.PlaySFX(SoundType.MainBaseHit);
    }


}