using System.Collections;
using System.Collections.Generic;
using Mirror;
using TMPro;
using UnityEngine;

public class FpsController : NetworkBehaviour
{
    [Header("References")]
    public GameObject playerCamera;
    public TextMeshProUGUI healthText;
    public Canvas canvas;
    public Joystick joystick; // Inspector'dan atamayı unutma

    [Header("Settings")]
    public float playerSpeed = 5;
    public float jumpForce = 350;
    public float sensitivity = 10; // Mobil için hassasiyeti ayarlaman gerekebilir
    public ForceMode jumpMode = ForceMode.Impulse; // Mobil zıplama için Impulse daha iyidir
    public KeyCode jumpKey = KeyCode.Space;

    [HideInInspector]
    [SyncVar(hook = nameof(OnTeamChanged))]
    public Team team = Team.none;

    [HideInInspector]
    [SyncVar(hook = nameof(OnHealthChanged))]
    public int Health = 100;

    private float _xRotation;
    private Rigidbody rb;

    public void OnHealthChanged(int o, int n)
    {
        if (isLocalPlayer)
        {
            if (n <= 0)
            {
                switch (team)
                {
                    case Team.Blue:
                        GameManager.instance.SetRedScore(GameManager.instance.RedTeamScore + 1);
                        break;
                    case Team.Red:
                        GameManager.instance.SetBlueScore(GameManager.instance.BlueTeamScore + 1);
                        break;
                }
                SetTeam(Team.none);
                
            }
            healthText.text = "Health: " + n.ToString();
        }
    }

    public void OnTeamChanged(Team o, Team n)
    {
        // Null hatasını engellemek için GameManager kontrolü
        if (GameManager.instance == null) return;

        Transform spawnPoint = null;
        switch (n)
        {
            case Team.Blue: spawnPoint = GameManager.instance.blueSpawnPoint?.transform; break;
            case Team.Red: spawnPoint = GameManager.instance.redSpawnPoint?.transform; break;
            case Team.none: spawnPoint = GameManager.instance.defaultSpawnPoint?.transform; break;
        }

        if (spawnPoint != null)
        {
            transform.position = spawnPoint.position;
        }

        if (isServer) SetHealth(100);
    }

    public override void OnStartLocalPlayer()
    {
        rb = GetComponent<Rigidbody>();
        canvas.gameObject.SetActive(true);
        playerCamera.SetActive(true);
        
        // Mobilde imleç kilitlemeye gerek yok, ancak dokunmatik alanı kullanacağız
        Cursor.lockState = CursorLockMode.None;
    }

    [Command]
    public void SetTeam(Team team) => this.team = team;

    [Command(requiresAuthority = false)]
    public void SetHealth(int health) => Health = health;

    void Update()
    {
        if (!isLocalPlayer) return;

        HandleMovement();
        HandleRotation();
    }

    void HandleMovement()
    {
        // Joystick verilerini alıyoruz
        float moveX = joystick.Horizontal;
        float moveY = joystick.Vertical;

        Vector3 move = (transform.right * moveX + transform.forward * moveY).normalized;
        rb.velocity = new Vector3(move.x * playerSpeed, rb.velocity.y, move.z * playerSpeed);
    }

    void HandleRotation()
    {        
        if (Input.touchCount > 0)
        {
            foreach (Touch touch in Input.touches)
            {
                if (touch.position.x > Screen.width / 2)
                {
                    float mouseX = touch.deltaPosition.x * sensitivity * Time.deltaTime;
                    float mouseY = touch.deltaPosition.y * sensitivity * Time.deltaTime;

                    transform.Rotate(Vector3.up * mouseX);

                    _xRotation -= mouseY;
                    _xRotation = Mathf.Clamp(_xRotation, -85, 85);
                    playerCamera.transform.localRotation = Quaternion.Euler(_xRotation, 0, 0);
                }
            }
        }
    }

    public void Shoot()
    {
        if (!isLocalPlayer) return;

        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out RaycastHit hit))
        {
            if (hit.transform.CompareTag("Player"))
            {
                FpsController target = hit.transform.GetComponent<FpsController>();
                if (target != null && target.team != team)
                {
                    target.SetHealth(target.Health - 10);
                }
            }
        }
    }

    public void Jump()
    {
        if (isLocalPlayer && isGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, jumpMode);
        }
    }

    bool isGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.2f);
    }
}

public enum Team
{
    Red, Blue, none
}