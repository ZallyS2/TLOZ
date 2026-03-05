using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    //Componentes
    public CharacterController controller;
    public Animator animator;

    //Movimentos
    public float moveSpeed;
    public float rotationSpeed;
    Vector3 moveDirection;
    
    //animações
    bool isAttackign;
    float attackCooldown;


    void Start()
    {
        //Outra opção para conectar componente com codigo 
        //controller = GetComponent<CharacterController>();
        //animator = GetComponent<Animator>();
    }

    void Update()
    {
        Move();
        Attack();
        UpdateAttackState();
    }


    void Move() 
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        moveDirection = new Vector3(horizontal, 0f, vertical);

        if(moveDirection != Vector3.zero && !isAttackign)
        {
            //Calcula onde o personagem ta olhando e rotaciona ele suavemente
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            controller.Move(moveDirection * moveSpeed * Time.deltaTime);

        }

        animator.SetFloat("Speed", moveDirection.magnitude); 
    }


    //Executa animação de atacar
    void Attack()
    {
        if(Input.GetMouseButtonDown(0) && !isAttackign)
        {
            animator.SetTrigger("Attack");
            isAttackign = true;

            attackCooldown = 0.53f;
        }
    }


    //Para a animação de atacar
    void UpdateAttackState()
    {
        if(isAttackign)
        {
            attackCooldown -= Time.deltaTime;
            if(attackCooldown <= 0f)
            {
                isAttackign = false;
            }
        }
    }

}
