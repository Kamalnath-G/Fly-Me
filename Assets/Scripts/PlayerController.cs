using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public bool isLowEnough;
    public bool isGround;

    public float floatForce;
    private float gravityModifier = 1.5f;
    private Rigidbody playerRb;

    public ParticleSystem bombExplosionParticle;
    public ParticleSystem coinExplosionParticle;

    private AudioSource playerAudio;
    public AudioClip moneySound;
    public AudioClip explodeSound;


    // Start is called before the first frame update
    void Start()
    {
        Physics.gravity *= gravityModifier;
        playerRb = GetComponent<Rigidbody>();
        playerAudio = GetComponent<AudioSource>();

        // Apply a small upward force at the start of the game
        playerRb.AddForce(Vector3.up * 5);
    }

    // Update is called once per frame
    void Update()
    {
        CheckingBoundaries();
        // While space is pressed and player is low enough, float up
        if (Input.GetKey(KeyCode.Space) && !GameManager.Instance.isGameOver && isLowEnough)
        {
            playerRb.AddForce(Vector3.up * floatForce * Time.deltaTime);
        }

        if(isGround && !GameManager.Instance.isGameOver)
        {
            playerRb.AddForce(Vector3.up * 35);
        }

    }
    private void CheckingBoundaries()
    {
        if (transform.position.y <= 13f)
        {
            isLowEnough = true;
        }
        else
        {
            isLowEnough = false;
        }
        if (transform.position.y <= 0)
        {
            isGround = true;
        }
        else
        {
            isGround = false;
        }
    }
    private void OnCollisionEnter(Collision other)
    {
        // if player collides with bomb, explode and set gameOver to true
        if (other.gameObject.CompareTag("Bomb"))
        {
            bombExplosionParticle.Play();
            playerAudio.PlayOneShot(explodeSound, 1.0f);
            GameManager.Instance.isGameOver = true;
            Destroy(other.gameObject);
        } 

        // if player collides with money, add score and explode
        else if (other.gameObject.CompareTag("Money"))
        {
            coinExplosionParticle.Play();
            GameManager.Instance.score += 10;
            playerAudio.PlayOneShot(moneySound, 1.0f);
            Destroy(other.gameObject);
        }
    }
}