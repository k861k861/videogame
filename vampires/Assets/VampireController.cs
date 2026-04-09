using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UI;

public class VampireController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 0.009f;
    public float leftLimit = -8f;
    public float rightLimit = 8f;

    [Header("Health")]
    public int maxHealth = 100;
    private int currentHealth;

    [Header("References")]
    public HeroController hero;
    public Transform coffin;
    public Slider healthBar;
    public GameObject healthBarObject;
    public GameObject vampireLabelObject;
    public float coffinDistance = 1f;

    [Header("State")]
    public bool canMove = false;

    private bool shownAttackHint = false;
    private bool shownBloodHint = false;
    private bool shownCoffinHint = false;

    void Start()
    {
        currentHealth = maxHealth;
        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = maxHealth;
        }

        if (healthBarObject != null)
            healthBarObject.SetActive(false);
        if (vampireLabelObject != null)
            vampireLabelObject.SetActive(false);
    }

    public void ShowHealthBar()
    {
        if (healthBarObject != null)
            healthBarObject.SetActive(true);
        if (vampireLabelObject != null)
            vampireLabelObject.SetActive(true);
    }

    void Update()
    {
        if (!canMove) return;

        float moveX = 0f;

        if (Keyboard.current.leftArrowKey.isPressed ||
            Keyboard.current.aKey.isPressed)
            moveX = -1f;
        else if (Keyboard.current.rightArrowKey.isPressed ||
                 Keyboard.current.dKey.isPressed)
            moveX = 1f;

        if (moveX != 0)
        {
            float newX = transform.position.x +
                moveX * moveSpeed;
            newX = Mathf.Clamp(newX, leftLimit, rightLimit);
            transform.position = new Vector3(newX,
                transform.position.y,
                transform.position.z);
        }

        if (Keyboard.current.iKey.wasPressedThisFrame)
        {
            if (hero != null && !hero.isDead)
            {
                hero.TakeDamage();
                StartCoroutine(AttackFlash());

                if (!shownAttackHint)
                {
                    shownAttackHint = true;
                    DialogueSystem ds =
                        FindFirstObjectByType
                        <DialogueSystem>();
                    if (ds != null)
                        ds.HideHint();
                }
            }
        }

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (hero != null && hero.isDead
                && !hero.isBloodSucked)
            {
                float distToHero = Vector2.Distance(
                    transform.position,
                    hero.transform.position);

                DialogueSystem ds =
                    FindFirstObjectByType<DialogueSystem>();

                if (distToHero < 1.5f)
                {
                    hero.GetBloodSucked();
                    StartCoroutine(AttackFlash());

                    if (!shownCoffinHint)
                    {
                        shownCoffinHint = true;
                        if (ds != null)
                            ds.ShowHint(
                                "Return to your coffin!");
                    }
                }
                else
                {
                    if (!shownBloodHint)
                    {
                        shownBloodHint = true;
                        if (ds != null)
                            ds.ShowHint(
                                "Get closer to the body!");
                    }
                }
            }
        }

        if (hero != null && hero.isBloodSucked
            && coffin != null)
        {
            float distToCoffin = Vector2.Distance(
                transform.position, coffin.position);

            if (distToCoffin < coffinDistance)
            {
                canMove = false;
                shownAttackHint = false;
                shownBloodHint = false;
                shownCoffinHint = false;
                hero.Revive();

                DialogueSystem ds =
                    FindFirstObjectByType<DialogueSystem>();
                if (ds != null)
                    ds.StartNewRound();
            }
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(
            currentHealth, 0, maxHealth);

        if (healthBar != null)
            healthBar.value = currentHealth;

        StartCoroutine(HurtFlash());
        Debug.Log("Vampire HP: " + currentHealth);
    }

    IEnumerator HurtFlash()
    {
        var sr = GetComponent<SpriteRenderer>();
        sr.color = Color.white;
        yield return new WaitForSeconds(0.1f);
        sr.color = Color.red;
    }

    IEnumerator AttackFlash()
    {
        var sr = GetComponent<SpriteRenderer>();
        sr.color = Color.white;
        yield return new WaitForSeconds(0.05f);
        sr.color = Color.red;
    }
}