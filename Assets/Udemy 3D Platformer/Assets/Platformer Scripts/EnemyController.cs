using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float moveSpeed, turnSpeed;
    public Transform[] patrolPoints;
    private int currentPatrolPoint;
    private Vector3 moveDirection, lookTarget;
    private float yStore;

    public Rigidbody theRB;

    private PlayerController thePlayer;

    public enum EnemyState { idle, patrolling, chasing, returning };
    public EnemyState currentState;

    public float waitTime, waitChance;
    private float waitCounter;

    public float chaseDistance, chaseSpeed, loseDistance;

    public float waitBeforeReturning;
    private float returnCounter;

    public float hopForce, waitToChase;
    private float chaseWaitCounter;

    public float waitBeforeDieing = .5f, squashSpeed;
    private float dieingCounter;
    public GameObject deathEffect;

    // Start is called before the first frame update
    void Start()
    {
        thePlayer = FindObjectOfType<PlayerController>();

        foreach(Transform pp in patrolPoints)
        {
            pp.parent = null;
        }

        currentState = EnemyState.idle;

        waitCounter = waitTime;
    }

    // Update is called once per frame
    void Update()
    {
        if (dieingCounter > 0)
        {
            dieingCounter -= Time.deltaTime;
            theRB.linearVelocity = new Vector3(0f, theRB.linearVelocity.y, 0f);

            transform.localScale = Vector3.Lerp(transform.localScale, new Vector3(1.25f, .5f, 1.25f), squashSpeed * Time.deltaTime);

            if (dieingCounter <= 0)
            {
                if (deathEffect != null)
                {
                    Instantiate(deathEffect, transform.position, Quaternion.identity);
                }

                AudioManager.instance.PlaySFX(6);

                Destroy(gameObject);
            }
        }
        else
        {

            switch (currentState)
            {
                case EnemyState.idle:

                    yStore = theRB.linearVelocity.y;
                    theRB.linearVelocity = new Vector3(0f, yStore, 0f);

                    waitCounter -= Time.deltaTime;
                    if (waitCounter <= 0)
                    {
                        currentState = EnemyState.patrolling;

                        NextPatrolPoint();
                    }

                    break;

                case EnemyState.patrolling:

                    yStore = theRB.linearVelocity.y;
                    moveDirection = patrolPoints[currentPatrolPoint].position - transform.position;

                    moveDirection.y = 0f;
                    moveDirection.Normalize();

                    theRB.linearVelocity = moveDirection * moveSpeed;
                    theRB.linearVelocity = new Vector3(theRB.linearVelocity.x, yStore, theRB.linearVelocity.z);

                    if (Vector3.Distance(transform.position, patrolPoints[currentPatrolPoint].position) <= .1f)
                    {
                        NextPatrolPoint();
                    }
                    else
                    {
                        lookTarget = patrolPoints[currentPatrolPoint].position;
                    }

                    break;

                case EnemyState.chasing:

                    lookTarget = thePlayer.transform.position;

                    if (chaseWaitCounter > 0)
                    {
                        chaseWaitCounter -= Time.deltaTime;
                    }
                    else
                    {

                        yStore = theRB.linearVelocity.y;
                        moveDirection = thePlayer.transform.position - transform.position;

                        moveDirection.y = 0f;
                        moveDirection.Normalize();

                        theRB.linearVelocity = moveDirection * chaseSpeed;
                        theRB.linearVelocity = new Vector3(theRB.linearVelocity.x, yStore, theRB.linearVelocity.z);

                    }

                    if (Vector3.Distance(thePlayer.transform.position, transform.position) > loseDistance)
                    {
                        currentState = EnemyState.returning;

                        returnCounter = waitBeforeReturning;
                    }

                    break;

                case EnemyState.returning:

                    returnCounter -= Time.deltaTime;
                    if (returnCounter <= 0)
                    {
                        currentState = EnemyState.patrolling;
                    }

                    break;
            }

            if (currentState != EnemyState.chasing)
            {
                if (Vector3.Distance(thePlayer.transform.position, transform.position) < chaseDistance)
                {
                    currentState = EnemyState.chasing;

                    theRB.linearVelocity = Vector3.up * hopForce;
                    chaseWaitCounter = waitToChase;
                }
            }

            lookTarget.y = transform.position.y;
            //transform.LookAt(lookTarget);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookTarget - transform.position), turnSpeed * Time.deltaTime);
        }
    }

    public void NextPatrolPoint()
    {
        if (Random.Range(0f, 100f) < waitChance)
        {
            waitCounter = waitTime;
            currentState = EnemyState.idle;
        }
        else
        {

            currentPatrolPoint++;

            if (currentPatrolPoint >= patrolPoints.Length)
            {
                currentPatrolPoint = 0;
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Player" && dieingCounter == 0)
        {
            PlayerHealthController.instance.DamagePlayer();

            chaseWaitCounter = waitToChase;
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.tag == "Player" && dieingCounter == 0)
        {
            PlayerHealthController.instance.DamagePlayer();

            chaseWaitCounter = waitToChase;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            //Destroy(gameObject);

            dieingCounter = waitBeforeDieing;

            AudioManager.instance.PlaySFX(7);

            thePlayer.Bounce();
        }
    }
}
