using UnityEngine;

public class HeroController : MonoBehaviour
{
    public float walkSpeed = 0.015f;
    public float stopXPosition = -5.5f;
    public bool hasArrived = false;
    private Vector3 startPosition;
    public int runNumber = 0;
    public Transform vampire;
    public Transform coffin;
    public DialogueSystem dialogueSystem;

    private float attackTimer = 0f;
    public float attackRate = 2f;
    private GameObject slashEffect;

    public bool isDead = false;
    public bool isBloodSucked = false;
    public bool canFight = false;

    private float jumpTimer = 0f;
    public float jumpRate = 4f;
    private bool isJumping = false;
    private float jumpProgress = 0f;

    public float entryStartX = -12f;
    public float attackRange = 1.5f;
    private float groundY;

    void Start()
    {
        groundY = transform.position.y;

        transform.position = new Vector3(
            entryStartX,
            groundY,
            transform.position.z);

        startPosition = transform.position;

        slashEffect = new GameObject("HeroSlash");
        slashEffect.transform.SetParent(transform);
        var sr = slashEffect.AddComponent<SpriteRenderer>();
        sr.sprite = GetComponent<SpriteRenderer>().sprite;
        sr.color = new Color(1f, 1f, 1f, 0.8f);
        slashEffect.transform.localScale =
            new Vector3(2f, 0.2f, 1f);
        slashEffect.transform.localPosition =
            new Vector3(1f, 0f, 0f);
        slashEffect.SetActive(false);
    }

    void Update()
    {
        if (isDead) return;
        if (vampire == null) return;

        if (!hasArrived)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                new Vector2(stopXPosition, groundY),
                walkSpeed * Time.deltaTime * 60f);

            if (Mathf.Abs(transform.position.x
                - stopXPosition) < 0.05f)
            {
                hasArrived = true;
                transform.position = new Vector3(
                    stopXPosition, groundY,
                    transform.position.z);
                Debug.Log("Hero arrived!");
            }
        }
        else if (canFight)
        {
            float dist = Vector2.Distance(
                transform.position, vampire.position);

            if (dist > attackRange)
            {
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    new Vector2(
                        vampire.position.x, groundY),
                    walkSpeed * Time.deltaTime * 60f);

                jumpTimer += Time.deltaTime;
                if (jumpTimer >= jumpRate && !isJumping)
                {
                    jumpTimer = 0f;
                    isJumping = true;
                    jumpProgress = 0f;
                }

                if (isJumping)
                {
                    jumpProgress += Time.deltaTime * 3f;
                    float jumpY = Mathf.Sin(
                        jumpProgress * Mathf.PI) * 0.5f;
                    transform.position = new Vector3(
                        transform.position.x,
                        groundY + jumpY,
                        transform.position.z);

                    if (jumpProgress >= 1f)
                    {
                        isJumping = false;
                        jumpProgress = 0f;
                        transform.position = new Vector3(
                            transform.position.x,
                            groundY,
                            transform.position.z);
                    }
                }
            }
            else
            {
                attackTimer += Time.deltaTime;
                if (attackTimer >= attackRate)
                {
                    attackTimer = 0f;
                    StartCoroutine(ShowSlash());
                    VampireController vc = vampire
                        .GetComponent<VampireController>();
                    if (vc != null)
                        vc.TakeDamage(runNumber + 1);
                    Debug.Log("Hero attacks!");
                }
            }
        }
    }

    System.Collections.IEnumerator ShowSlash()
    {
        slashEffect.SetActive(true);
        yield return new WaitForSeconds(0.1f);
        slashEffect.SetActive(false);
    }

    public void TakeDamage()
    {
        if (isDead) return;
        isDead = true;
        hasArrived = false;
        canFight = false;
        attackTimer = 0f;
        isJumping = false;

        StartCoroutine(DiePose());

        if (dialogueSystem != null)
        {
            dialogueSystem.ShowHint(
                "Press E near body to drink blood!");
            Debug.Log("E hint triggered!");
        }
        else
        {
            Debug.LogError(
                "DialogueSystem is NULL on Hero! " +
                "Drag Canvas into Dialogue System field!");
        }

        Debug.Log("Hero dies!");
    }

    System.Collections.IEnumerator DiePose()
    {
        var sr = GetComponent<SpriteRenderer>();
        sr.color = new Color(0.3f, 0f, 0f);
        transform.rotation = Quaternion.Euler(0f, 0f, 90f);
        transform.position = new Vector3(
            transform.position.x,
            groundY - 0.1f,
            transform.position.z);
        yield return null;
    }

    public void GetBloodSucked()
    {
        StartCoroutine(BloodSuckSequence());
    }

    System.Collections.IEnumerator BloodSuckSequence()
    {
        isBloodSucked = true;
        var sr = GetComponent<SpriteRenderer>();

        for (float f = 1f; f >= 0f; f -= 0.1f)
        {
            sr.color = new Color(0.3f, 0f, 0f, f);
            yield return new WaitForSeconds(0.05f);
        }

        gameObject.SetActive(false);
        Debug.Log("Body gone! Go back to coffin!");
    }

    public void Revive()
    {
        runNumber++;
        isDead = false;
        isBloodSucked = false;
        isJumping = false;
        jumpProgress = 0f;
        jumpTimer = 0f;
        canFight = false;
        attackTimer = 0f;

        gameObject.SetActive(true);
        transform.rotation = Quaternion.identity;
        transform.position = new Vector3(
            entryStartX, groundY,
            transform.position.z);

        var sr = GetComponent<SpriteRenderer>();
        sr.color = Color.blue;

        Debug.Log("Hero revives! Run: " + runNumber);
    }
}