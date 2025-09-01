using System.Collections;
using UnityEngine;

public class WeaponParent : MonoBehaviour
{
    public Transform weaponHolder; // Assign the empty object that holds the weapon
    public SpriteRenderer characterRenderer, weaponRenderer;
    public Animator animator;
    public float attackCooldown = 0.3f;
    private bool canAttack = true;

    public Transform circleOrigin;
    public float radius;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && canAttack)
        {
            Attack();
        }

        UpdateWeaponPosition();
    }

    private void Attack()
    {
        canAttack = false;
        animator.SetTrigger("Attack");
        StartCoroutine(ResetAttackCooldown());
    }

    private IEnumerator ResetAttackCooldown()
    {
        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }
    private void UpdateWeaponPosition()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f; // Ensure the weapon stays in 2D space

        Vector2 direction = (mousePosition - transform.position).normalized;

        // Position the weapon in front of the player
        weaponHolder.position = (Vector2)transform.position + direction * 0.5f;

        // Rotate the weapon to face the mouse
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        weaponHolder.rotation = Quaternion.Euler(0, 0, angle);

        // Flip the weapon sprite when facing left
        bool facingLeft = direction.x < 0;
        weaponRenderer.flipY = facingLeft;
        weaponHolder.localScale = new Vector3(1, facingLeft ? -1 : 1, 1);
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Vector3 position = circleOrigin == null ? Vector3.zero : circleOrigin.position;
        Gizmos.DrawWireSphere(position, radius);
    }
}
